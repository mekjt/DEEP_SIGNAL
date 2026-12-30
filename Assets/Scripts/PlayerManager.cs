using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    private static PlayerManager Instance;

    [Header("Player")]
    [SerializeField] private GameObject User;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
