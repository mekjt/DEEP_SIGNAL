using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private MapManager Manager;
    [SerializeField] private int NextMapIndex;
    private bool IsTriggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (IsTriggered) return;
        if (other.gameObject.name != "User") return;

        PlayerMovecs player = other.GetComponent<PlayerMovecs>();
        if (player == null)
        {
            Debug.LogError("PlayerMovecs를 찾을 수 없습니다.");
            return;
        }

        IsTriggered = true;
        Debug.Log("플레이어가 골대에 진입했습니다.");
        player.NextMap(NextMapIndex);
        Manager.MoveToMap(NextMapIndex - 1);
    }
}
