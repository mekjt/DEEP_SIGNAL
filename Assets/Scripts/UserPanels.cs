using UnityEngine;

public class UserPanels : MonoBehaviour
{
    [SerializeField] private GameObject User;
    [SerializeField] private GameObject[] Panel;
    [SerializeField] private int Plaen;

    public void Panel1()
    {
        if (Panel != null && Plaen >= 0 && Plaen < Panel.Length && Panel[Plaen] != null)
        {
            Panel[Plaen].SetActive(false);
        }
    }
}
