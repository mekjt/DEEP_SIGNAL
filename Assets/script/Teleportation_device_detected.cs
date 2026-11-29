using UnityEngine;

public class Teleportation_device_detected : MonoBehaviour
{
    [Header("이거 는 안보이지 만 있음 ㅇㅇ")]
    private BoxCollider2D Ubx;//유저 박스콜라이더
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Ubx = GetComponent<BoxCollider2D>();
        Ubx.size = new Vector2(3, 3);
        Ubx.isTrigger = true;
    }

    // Update is called once per frame
    void Update()
    {

    }
    

}
