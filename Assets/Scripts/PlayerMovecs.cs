using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovecs : MonoBehaviour
{
    private Rigidbody2D Rb2D;
    public int MapIndex = 1;

    [SerializeField] private float MoveSpeed = 5f;
    [SerializeField] private float Acceleration = 8f;
    [SerializeField] private float Deceleration = 4f;
    [SerializeField] private float JumpForce = 5f;

    private bool IsGround;
    private float X;
    private float Y;

    private void Start()
    {
        Rb2D = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        X = 0f;
        Y = 0f;

        if (Keyboard.current.aKey.isPressed) X = -1f;
        if (Keyboard.current.dKey.isPressed) X = 1f;

        // 3번 맵: 탑다운 이동 (W/S 포함, 가속/감속)
        if (MapIndex == 3)
        {
            if (Keyboard.current.wKey.isPressed) Y = 1f;
            if (Keyboard.current.sKey.isPressed) Y = -1f;

            Vector2 inputDir = new Vector2(X, Y).normalized;
            Vector2 targetVelocity = inputDir * MoveSpeed;
            float rate = (inputDir != Vector2.zero) ? Acceleration : Deceleration;
            Rb2D.linearVelocity = Vector2.MoveTowards(Rb2D.linearVelocity, targetVelocity, rate * Time.deltaTime);
            return;
            if(MapIndex == 4)
            {
                MapIndex =  MapIndex - 1;
            }
        }

        // 그 외 맵: 횡스크롤 이동 + 점프
        if (X != 0f)
            Rb2D.linearVelocity = new Vector2(X * MoveSpeed, Rb2D.linearVelocityY);
        else
            Rb2D.linearVelocity = new Vector2(0f, Rb2D.linearVelocityY);

        if (Keyboard.current.wKey.wasPressedThisFrame && IsGround)
        {
            Rb2D.linearVelocity = new Vector2(Rb2D.linearVelocityX, JumpForce);
            IsGround = false;
        }
    }

    public void NextMap(int Index)
    {
        MapIndex = Index;
        Debug.Log("현재 맵 번호: " + MapIndex.ToString());
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);
                if (contact.normal.y > 0.5f)
                {
                    IsGround = true;
                    return;
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            IsGround = false;
        }
    }
}
