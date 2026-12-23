using UnityEngine;

public class User_Camera : MonoBehaviour
{
    [SerializeField] private Camera UserC;
    [SerializeField] private GameObject User;

    private void Start()
    {
        UserC.transform.position = new Vector3(0f, 0f, -10f);
    }

    private void Update()
    {
        UserC.transform.position = new Vector3(
            User.transform.position.x,
            User.transform.position.y + 1f,
            -10f);
    }
}
