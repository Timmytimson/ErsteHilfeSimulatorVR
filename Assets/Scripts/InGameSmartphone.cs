using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InGameSmartphone : MonoBehaviour
{
    public GameObject smartphone;

    public bool activeSmartphoneUI = true;

    [Header("First Selected Option")]
    [SerializeField] private GameObject _dialogFirst;

    // Start is called before the first frame update
    void Start()
    {
        DisplaySmartphoneUI();
    }
    public void ButtonPressed(InputAction.CallbackContext context)
    {
        if(context.performed)
        {
            DisplaySmartphoneUI();
        }
    }
    public void DisplaySmartphoneUI()
    {
        EventSystem.current.SetSelectedGameObject(_dialogFirst);

        if (activeSmartphoneUI)
        {
            smartphone.SetActive(false);
            activeSmartphoneUI = false;
            //Time.timeScale = 1;
        }
        else if(!activeSmartphoneUI) 
        { 
            smartphone.SetActive(true);
            activeSmartphoneUI = true;
            //Time.timeScale = 0;
        }
    }
}
