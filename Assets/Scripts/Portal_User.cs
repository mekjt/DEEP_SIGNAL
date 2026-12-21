using UnityEngine;

public class Portal_User : MonoBehaviour
{
    [Header("Visual Slices")]
    [SerializeField] private GameObject SliceTop;
    [SerializeField] private GameObject SliceMiddle;
    [SerializeField] private GameObject SliceBottom;

    public void SetVisible(bool T1, bool T2, bool T3)
    {
        SliceTop.SetActive(T1);
        SliceMiddle.SetActive(T2);
        SliceBottom.SetActive(T3);
    }
}
