using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    [SerializeField] private MapManager Manager;
    [SerializeField] private int NextMapIndex;
    private bool IsTriggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckGoal(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // The relay may be solved while the player is already inside the goal.
        if (NextMapIndex == 4) CheckGoal(other);
    }

    private void CheckGoal(Collider2D other)
    {
        if (IsTriggered || other.gameObject.name != "User") return;
        var player = other.GetComponent<PlayerMovecs>();
        if (!player) return;

        if (NextMapIndex == 4)
        {
            var puzzle = transform.root.GetComponentInChildren<LevelThreeLaserPuzzle>(true);
            if (puzzle && puzzle.IsSolved && Manager && Manager.MoveToEnd())
            {
                puzzle.TryComplete();
                IsTriggered = true;
                GameAudio.PlayDoorOpen();
            }
            return;
        }

        if (!Manager) return;
        if (!Manager.MoveToMap(NextMapIndex - 1)) return;
        IsTriggered = true;
        player.NextMap(NextMapIndex);
        GameAudio.PlayDoorOpen();
    }

    public void ResetGoal()
    {
        IsTriggered = false;
    }
}
