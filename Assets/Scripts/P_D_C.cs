using UnityEngine;

public class P_D_C : MonoBehaviour
{
    [SerializeField] private GameObject Pd1;
    [SerializeField] private GameObject Pd2;
    [SerializeField] private GameObject user;
    private BoxCollider2D Pbx;
    public bool Upc;

    private void Start()
    {
        Pbx = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (Upc)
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
