using UnityEngine;
using UnityEngine.InputSystem;

public class User_move : MonoBehaviour
{
    [SerializeField] private GameObject User;
    [SerializeField] private float MoveSpeed = 5f;
    private Rigidbody2D Urb;
    private BoxCollider2D Bx2D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Urb = GetComponent<Rigidbody2D>();
        Bx2D = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current == null)
        {
            Debug.Log("키보드가 없단 말이요!");
        }
        if(Urb == null)
        {
            Debug.Log("레지드 바디가 없어요!!!!");
            return;
        }
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            Urb.linearVelocity = new Vector2(-MoveSpeed, Urb.linearVelocity.y);
        }
        else if (Keyboard.current.aKey.wasReleasedThisFrame)
        {
            Urb.linearVelocity = new Vector2(0, Urb.linearVelocity.y);
        }

        if (Keyboard.current.dKey.isPressed)
        {
            Urb.linearVelocity = new Vector2(MoveSpeed, Urb.linearVelocity.y);
        }
        else if (Keyboard.current.dKey.wasReleasedThisFrame)
        {
            Urb.linearVelocity = new Vector2(0, Urb.linearVelocity.y);
        }
        if(Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            User.transform.position = new Vector3(User.transform.position.x, User.transform.position.y + 10, User.transform.position.z);
        }
    }
}
