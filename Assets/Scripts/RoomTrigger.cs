using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    [SerializeField] private GameObject Door;
    private bool isOpen;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("User")) return;
        if (Door == null)
        {
            Debug.LogError("Door가 연결되지 않았습니다.");
            return;
        }

        if (isOpen) return;
        isOpen = true;
        Door.SetActive(false);
        GameAudio.PlayDoorOpen();
        Debug.Log("문 비활성화 완료");
    }

    public void RestoreDoor()
    {
        if (Door != null) Door.SetActive(true);
        isOpen = false;
    }
}
