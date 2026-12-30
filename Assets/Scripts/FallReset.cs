using UnityEngine;
using UnityEngine.InputSystem;

public class FallReset : MonoBehaviour
{
    [SerializeField] private GameObject User;
    [SerializeField] private GameObject Re_pos;
    [SerializeField] private GameObject RE_black;
    [SerializeField] private bool RE_blackB;
    [SerializeField, Min(1f)] private float firstRoomFallDistance = 8f;
    private Rigidbody2D UserRB;
    private PlayerMovecs player;
    private MapManager maps;

    private void Start()
    {
        if (!User) User = gameObject;
        UserRB = User.GetComponent<Rigidbody2D>();
        player = User.GetComponent<PlayerMovecs>();
        maps = GetComponentInParent<MapManager>();
        if (!maps) maps = FindAnyObjectByType<MapManager>();
        RE_blackB = false;
    }

    private void Update()
    {
        if (!User || !player) return;
        bool resetPressed = Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
        if (player.MapIndex == 1 && maps && maps.TryGetSpawnPosition(0, out Vector3 firstSpawn))
        {
            // Room 1 has a lower floor. Reset only after falling well below its spawn.
            if (User.transform.position.y < firstSpawn.y - firstRoomFallDistance || resetPressed)
                Respawn(firstSpawn);
            RE_blackB = false;
            return;
        }
        // Keep the existing room 2 pit/reset interaction.
        if (player.MapIndex == 2 && RE_blackB && resetPressed && Re_pos)
            Respawn(Re_pos.transform.position);
    }

    private void Respawn(Vector3 position)
    {
        User.transform.position = position;
        if (UserRB)
        {
            UserRB.linearVelocity = Vector2.zero;
            UserRB.angularVelocity = 0f;
        }
        RE_blackB = false;
        GameAudio.PlayFailure();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("RUS")) RE_blackB = true;
    }
}
