using UnityEngine;

public class URC : MonoBehaviour
{
    private int RoomCheek;
    private BoxCollider2D Ubx;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RoomCheek = 0;
        Ubx = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(RoomCheek);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("nextRoom"))
        {
            Debug.Log("다음 공간 확인");
            RoomCheek++;
        }
    }
}
