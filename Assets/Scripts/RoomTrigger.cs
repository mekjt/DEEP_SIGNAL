using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    [SerializeField] private GameObject Door;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("감지 오브젝트: " + collision.name);
        Debug.Log("감지 태그: " + collision.tag);

        Debug.Log("비교 결과: " + collision.CompareTag("User").ToString());

        if (collision.CompareTag("User"))
        {
            Debug.Log("User 감지 성공");

            if (Door == null)
            {
                Debug.LogError("Door가 연결되지 않았습니다.");
                return;
            }

            Door.SetActive(false);
            Debug.Log("문 비활성화 완료");
        }
    }
}
