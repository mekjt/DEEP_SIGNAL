using UnityEngine;
using UnityEngine.InputSystem;

public class P_D_C : MonoBehaviour
{
    [SerializeField] private GameObject Pd1;
    [SerializeField] private GameObject Pd2;
    [SerializeField] private GameObject user;
    private BoxCollider2D Pbx;
    public bool Upc;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      Pbx = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        ////if (Pd1 != null && Pd2 != null)
        ////{
        ////    Debug.Log("포탈 장치가 정상임");
        ////}
        //if (Pd2 == null || Pd1 == null)
        //{
        //    Debug.Log("포탈 장치가 인식되지 않음");
        //}
        //Debug.Log(Upc);
        if (Keyboard.current.eKey.isPressed && Upc == true)
        {
            user.transform.position = Pd2.transform.position;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Pd1"))
        {
            Debug.Log("포탈 장치 확인됨");
            Upc = true;
        }
        if (collision.CompareTag("Pd2"))
        {
            Debug.Log("포탈 장치 확인됨");
            Upc = false;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Pd1"))
        {
            Debug.Log("포탈 장치가 확인 되지 않음");
            Upc = false;
        }
        if (collision.CompareTag("Pd2"))
        {
            Debug.Log("포탈 장치가 확인 되지 않음");
            Upc = false;
        }
    }
}
