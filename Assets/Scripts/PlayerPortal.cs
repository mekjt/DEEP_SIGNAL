using UnityEngine;

public class PlayerPortal : MonoBehaviour
{
    [SerializeField] private PortalManager Manager;
    [SerializeField] private PlayerPortalTriggers Triggers;
    [SerializeField] private GameObject PortalUserPrefab;
    [SerializeField] private float TeleportRange = 0.5f;

    private Portal CurrentPortal;
    private Portal_User PortalUser;
    private bool CanTeleport = true;

    private void Update()
    {
        if (Triggers == null || Manager == null || PortalUserPrefab == null)
        {
            Debug.LogError("필수 참조가 연결되지 않았습니다.");
            return;
        }

        bool t1 = Triggers.PlayerPortalTrigger1B;
        bool t2 = Triggers.PlayerPortalTrigger2B;
        bool t3 = Triggers.PlayerPortalTrigger3B;

        // 세 트리거가 모두 꺼져 있으면 상태 초기화
        if (!(t1 | t2 | t3))
        {
            if (PortalUser != null)
            {
                Destroy(PortalUser.gameObject);
            }
            PortalUser = null;
            CurrentPortal = null;
            CanTeleport = true;
            return;
        }

        if (CurrentPortal == null) return;
        if (!CanTeleport || CurrentPortal.PortalIndex != 1) return;

        if (PortalUser == null)
        {
            Vector3 destination = Manager.GetPortalPosition(CurrentPortal.SetIndex, CurrentPortal.DestinationIndex);
            GameObject obj = Instantiate(PortalUserPrefab, destination, Quaternion.identity);
            PortalUser = obj.GetComponent<Portal_User>();
            if (PortalUser == null)
            {
                Debug.LogError("User_Portal에 Portal_User가 없습니다.");
                Destroy(obj);
                return;
            }
        }

        PortalUser.SetVisible(t1, t2, t3);

        if (Vector2.Distance(transform.position, CurrentPortal.transform.position) <= TeleportRange)
        {
            CanTeleport = false;
            transform.position = Manager.GetPortalPosition(CurrentPortal.SetIndex, CurrentPortal.DestinationIndex);
            GameAudio.PlayPortal();
            Destroy(PortalUser.gameObject);
            PortalUser = null;
            Triggers.SetTriggerState(0, false);
            Triggers.SetTriggerState(1, false);
            Triggers.SetTriggerState(2, false);
            CurrentPortal = null;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Portal portal = collision.GetComponentInParent<Portal>();
        if (portal != null)
        {
            CurrentPortal = portal;
        }
    }
}
