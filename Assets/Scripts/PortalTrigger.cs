using System.Collections.Generic;
using UnityEngine;

public class PortalTrigger : MonoBehaviour
{
    [SerializeField] private PlayerPortalTriggers PlayerTriggers;
    [SerializeField] private List<GameObject> PlayerPortalTrigger = new List<GameObject>();

    private Portal CurrentPortal;

    private void Awake()
    {
        CurrentPortal = GetComponentInParent<Portal>();
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        for (int i = 0; i < PlayerPortalTrigger.Count; i++)
        {
            if (collider.gameObject == PlayerPortalTrigger[i])
            {
                PlayerTriggers.SetTriggerState(i, true);
                PlayerTriggers.SetCurrentPortal(CurrentPortal);
                Debug.Log(string.Format("Portal Trigger {0} Enter", i + 1));
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        for (int i = 0; i < PlayerPortalTrigger.Count; i++)
        {
            if (collider.gameObject == PlayerPortalTrigger[i])
            {
                PlayerTriggers.SetTriggerState(i, false);
                Debug.Log(string.Format("Portal Trigger {0} Exit", i + 1));
            }
        }
    }
}
