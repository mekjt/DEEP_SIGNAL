using UnityEngine;
using UnityEngine.InputSystem;

public class FallReset : MonoBehaviour
{
    [SerializeField] private GameObject User;
    [SerializeField] private GameObject Re_pos;
    [SerializeField] private GameObject RE_black;
    [SerializeField] private bool RE_blackB;
    private Rigidbody2D UserRB;

    private void Start()
    {
        RE_blackB = false;
        UserRB = User.GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (RE_blackB && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            User.transform.position = Re_pos.transform.position;
            if (UserRB != null)
            {
                UserRB.linearVelocity = Vector2.zero;
                UserRB.angularVelocity = 0f;
            }
            RE_blackB = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("RUS"))
        {
            RE_blackB = true;
        }
    }
}
