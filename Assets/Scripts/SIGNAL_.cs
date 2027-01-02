using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

public class SIGNAL_ : MonoBehaviour
{
    BoxCollider2D boxCollider2D;
    [Header("이건는 신호 보내기 캔버스 용")]
    [SerializeField] GameObject PickOn;
    [Header("이거는 신호가 켜졌는지 확인")]
    [SerializeField] public bool Picktriggers;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Picktriggers = false;
        PickOn.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.eKey.isPressed && PickOn.activeSelf == true)
        {
            Picktriggers = true;
            PickOn.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "User" && Picktriggers == false)
        {
            PickOn.gameObject.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        PickOn.gameObject.SetActive(false);
    }
}