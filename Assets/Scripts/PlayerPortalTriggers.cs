using UnityEngine;

public class PlayerPortalTriggers : MonoBehaviour
{
    public bool PlayerPortalTrigger1B;
    public bool PlayerPortalTrigger2B;
    public bool PlayerPortalTrigger3B;
    public Portal CurrentPortal;

    public void SetTriggerState(int index, bool state)
    {
        switch (index)
        {
            case 0: PlayerPortalTrigger1B = state; break;
            case 1: PlayerPortalTrigger2B = state; break;
            case 2: PlayerPortalTrigger3B = state; break;
        }
    }

    public void SetCurrentPortal(Portal portal)
    {
        CurrentPortal = portal;
    }
}
