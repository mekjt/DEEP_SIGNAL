using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class sleep_ : MonoBehaviour
{
    [SerializeField] SIGNAL_ sIGNAL_;

    [Header("이거 수면 할거임 질문용")]
    [SerializeField] private GameObject SLEEP;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SLEEP.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(sIGNAL_.Picktriggers == true && Keyboard.current.eKey.wasPressedThisFrame)
        {
            SLEEP.gameObject.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        SLEEP.gameObject.SetActive(false);
    }
}
