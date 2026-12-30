using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapManager : MonoBehaviour
{
    public static event Action ReachedEnd;

    // TEMP: manual trigger while the automatic ending overlay on map 4 is disabled.
    public static void NotifyReachedEnd() => ReachedEnd?.Invoke();

    [Header("Maps")]
    [SerializeField] private GameObject[] Maps;

    [Header("Player")]
    [SerializeField] private GameObject User;
    [SerializeField] private Transform[] SpawnPositions;

    [Header("End Room")]
    [SerializeField] private GameObject EndRoom;
    [SerializeField] private Transform EndSpawn;

    [Header("Map Rotation")]
    [SerializeField] private Transform Map3;
    [SerializeField] private float RotationAngle = 90f;
    [SerializeField] private float RotationDuration = 2f;
    [SerializeField] private float RotationInterval = 15f;

    private int CurrentMap;
    private bool IsChanging;
    private bool IsRotating;
    private Rigidbody2D UserRB;
    private float DefaultGravity;
    private Quaternion InitialMap3Rotation;

    public int CurrentMapNumber => CurrentMap + 1;

    public Transform CameraMapRoot
    {
        get
        {
            if (Maps != null && CurrentMap >= 0 && CurrentMap < Maps.Length && Maps[CurrentMap])
                return Maps[CurrentMap].transform;
            return EndRoom ? EndRoom.transform : null;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureSingleGameplayScene()
    {
        Scene active = SceneManager.GetActiveScene();
        if (active.name != "Room") return;

        // The Editor can keep Mains.unity and Room.unity loaded together. Hide and unload
        // any extra scene so its Canvas, EventSystem and AudioListener do not break gameplay.
        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            Scene other = SceneManager.GetSceneAt(i);
            if (other == active || !other.isLoaded) continue;
            foreach (var root in other.GetRootGameObjects()) root.SetActive(false);
            SceneManager.UnloadSceneAsync(other);
        }
    }

    private void Start()
    {
        EnsureSingleGameplayScene();
        UserRB = User.GetComponent<Rigidbody2D>();
        DefaultGravity = UserRB.gravityScale;
        if (Map3) InitialMap3Rotation = Map3.rotation;
        IsRotating = false;

        CurrentMap = Mathf.Clamp(GameProgress.GetStartMap(), 0, Maps.Length - 1);
        if (Map3) Map3.rotation = InitialMap3Rotation;

        for (int i = 0; i < Maps.Length; i++)
        {
            Maps[i].SetActive(i == CurrentMap);
        }

        if (ResolveEndRoom()) EndRoom.SetActive(false);

        User.transform.position = SpawnPositions[CurrentMap].position;
        if (UserRB) UserRB.gravityScale = CurrentMap == 2 ? 0f : DefaultGravity;
        var player = User.GetComponent<PlayerMovecs>();
        if (player) player.NextMap(CurrentMap + 1);

        GameplayMenuController.EnsureInScene();
        StartCoroutine(AutoRotateMap());
    }

    public void SaveCheckpoint()
    {
        GameProgress.SaveMap(CurrentMap);
    }

    public void RestartCurrentMap()
    {
        Time.timeScale = 1f;
        SaveCheckpoint();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public bool MoveToMap(int MapIndex)
    {
        if (IsChanging) return false;
        if (MapIndex < 0 || MapIndex >= Maps.Length) return false;
        if (MapIndex == CurrentMap) return true;

        StartCoroutine(ChangeMap(MapIndex));
        return true;
    }

    public bool TryGetSpawnPosition(int mapIndex, out Vector3 position)
    {
        position = Vector3.zero;
        if (SpawnPositions == null || mapIndex < 0 || mapIndex >= SpawnPositions.Length || !SpawnPositions[mapIndex])
            return false;
        position = SpawnPositions[mapIndex].position;
        return true;
    }

    private bool ResolveEndRoom()
    {
        if (!EndRoom)
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name != "End Room") continue;
                EndRoom = root;
                break;
            }
        }
        if (EndRoom && !EndSpawn) EndSpawn = EndRoom.transform.Find("End spown");
        return EndRoom && EndSpawn;
    }

    public bool MoveToEnd()
    {
        if (IsChanging || !User || !ResolveEndRoom() || CurrentMap == Maps.Length) return false;
        StartCoroutine(ChangeToEnd());
        return true;
    }

    private IEnumerator ChangeToEnd()
    {
        IsChanging = true;
        yield return new WaitForSeconds(0.5f);
        if (CurrentMap >= 0 && CurrentMap < Maps.Length) Maps[CurrentMap].SetActive(false);
        EndRoom.SetActive(true);
        User.transform.position = EndSpawn.position;
        if (UserRB)
        {
            UserRB.linearVelocity = Vector2.zero;
            UserRB.angularVelocity = 0f;
            UserRB.gravityScale = DefaultGravity;
        }
        var player = User.GetComponent<PlayerMovecs>();
        if (player) player.NextMap(4);
        CurrentMap = Maps.Length;
        IsChanging = false;

        GameProgress.SaveCompleted();
        // TEMP: ending overlay is temporarily disabled while reviewing map 4 (End Room).
        // Restore this single call to re-enable GameplayMenuController.OnReachedEnd().
        // ReachedEnd?.Invoke();
    }

    private IEnumerator ChangeMap(int MapIndex)
    {
        IsChanging = true;
        yield return new WaitForSeconds(0.5f);

        if (CurrentMap >= 0 && CurrentMap < Maps.Length) Maps[CurrentMap].SetActive(false);
        else if (EndRoom) EndRoom.SetActive(false);
        Maps[MapIndex].SetActive(true);
        User.transform.position = SpawnPositions[MapIndex].position;

        if (UserRB != null)
        {
            UserRB.linearVelocity = Vector2.zero;
            UserRB.angularVelocity = 0f;

            // 3번째 방(탑다운 맵)에서는 중력을 끈다
            if (MapIndex == 2)
                UserRB.gravityScale = 0f;
            else
                UserRB.gravityScale = DefaultGravity;
        }

        CurrentMap = MapIndex;
        var player = User.GetComponent<PlayerMovecs>();
        if (player) player.NextMap(CurrentMap + 1);
        IsChanging = false;
        SaveCheckpoint();
    }

    private IEnumerator AutoRotateMap()
    {
        while (true)
        {
            yield return new WaitForSeconds(RotationInterval);
            if (CurrentMap == 2 && !IsRotating)
            {
                yield return StartCoroutine(RotateMapCoroutine());
            }
        }
    }

    private IEnumerator RotateMapCoroutine()
    {
        IsRotating = true;
        Quaternion StartRotation = Map3.rotation;
        Quaternion EndRotation = StartRotation * Quaternion.Euler(0f, 0f, RotationAngle);
        float ElapsedTime = 0f;

        while (ElapsedTime < RotationDuration)
        {
            ElapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(ElapsedTime / RotationDuration);
            Map3.rotation = Quaternion.Lerp(StartRotation, EndRotation, t);
            yield return null;
        }

        Map3.rotation = EndRotation;
        IsRotating = false;
    }
}
