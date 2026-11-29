using UnityEngine;

public class User_Camera : MonoBehaviour
{
    [SerializeField] private Camera UserC;
    [SerializeField] private GameObject User;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UserC.transform.position = new Vector3(0, 0, 3);
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(UserC.transform.position.ToString());
        UserC.transform.position = new Vector3
            (User.transform.position.x,
            User.transform.position.y,
            -10);
    }
}
