using UnityEngine;

public class LiiLevel3laserlauncher : MonoBehaviour
{
    [SerializeField] GameObject LaserLauncher;
    [SerializeField] private LineRenderer LineRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LineRenderer.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
