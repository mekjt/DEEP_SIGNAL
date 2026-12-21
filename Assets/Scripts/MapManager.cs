using System.Collections;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    [Header("Maps")]
    [SerializeField] private GameObject[] Maps;

    [Header("Player")]
    [SerializeField] private GameObject User;
    [SerializeField] private Transform[] SpawnPositions;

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

    private void Start()
    {
        UserRB = User.GetComponent<Rigidbody2D>();
        DefaultGravity = UserRB.gravityScale;

        for (int i = 0; i < Maps.Length; i++)
        {
            Maps[i].SetActive(i == CurrentMap);
        }

        User.transform.position = SpawnPositions[CurrentMap].position;
        StartCoroutine(AutoRotateMap());
    }

    public void MoveToMap(int MapIndex)
    {
        if (IsChanging) return;
        if (MapIndex < 0 || MapIndex >= Maps.Length) return;
        if (MapIndex == CurrentMap) return;

        StartCoroutine(ChangeMap(MapIndex));
    }

    private IEnumerator ChangeMap(int MapIndex)
    {
        IsChanging = true;
        yield return new WaitForSeconds(0.5f);

        Maps[CurrentMap].SetActive(false);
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
        IsChanging = false;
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
