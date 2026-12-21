using System.Collections.Generic;
using UnityEngine;

public class PortalManager : MonoBehaviour
{
    [System.Serializable]
    public class PortalSet
    {
        public GameObject Portal1;
        public GameObject Portal2;
    }

    [SerializeField] private List<PortalSet> PortalSets = new List<PortalSet>();

    public Vector3 GetPortalPosition(int SetIndex, int PortalIndex)
    {
        int set = SetIndex - 1;
        int portal = PortalIndex - 1;

        if (set < 0 || set >= PortalSets.Count)
        {
            Debug.LogError("잘못된 포탈 세트 인덱스입니다.");
            return Vector3.zero;
        }

        GameObject target = portal switch
        {
            0 => PortalSets[set].Portal1,
            1 => PortalSets[set].Portal2,
            _ => null
        };

        if (target == null)
        {
            Debug.LogError("목적지 포탈이 등록되지 않았습니다.");
            return Vector3.zero;
        }

        return target.transform.position;
    }
}
