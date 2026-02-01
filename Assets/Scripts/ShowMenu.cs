using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowMenu : MonoBehaviour
{
    public GameObject inGameMenu;

    [SerializeField] private RayInteractor rayInteractorRight, rayInteractorLeft;
    [SerializeField] private ChangeRayInteractorButton changeRayInteractorButton;

    void Update()
    {
        if (OVRInput.Get(OVRInput.Button.Four)) // 'Y'
        {
            inGameMenu.SetActive(true);
            rayInteractorRight.MaxRayLength = 5f;
            rayInteractorLeft.MaxRayLength = 5f;
            changeRayInteractorButton.setRaytoTriggerAndGrip();
        }
    }
}
