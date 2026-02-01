using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeRayInteractorButton : MonoBehaviour
{
    public ControllerSelector ControllerSelectorRight, ControllerSelectorLeft;
    public RayInteractor rayInteractorRight, rayInteractorLeft;


    //Änderung der Tastenbelegung: RayInteractor über Trigger, Grip oder beide Tasten steuern
    public void setRaytoTrigger()
    {
        ControllerSelectorRight.ControllerButtonUsage = Oculus.Interaction.Input.ControllerButtonUsage.TriggerButton;
        ControllerSelectorLeft.ControllerButtonUsage = Oculus.Interaction.Input.ControllerButtonUsage.TriggerButton;
        rayInteractorRight.MaxRayLength = 5f;
        rayInteractorLeft.MaxRayLength = 5f;
    }
    public void setRaytoTriggerAndGrip()
    {
        ControllerSelectorRight.ControllerButtonUsage = Oculus.Interaction.Input.ControllerButtonUsage.TriggerButton | Oculus.Interaction.Input.ControllerButtonUsage.GripButton;
        ControllerSelectorLeft.ControllerButtonUsage = Oculus.Interaction.Input.ControllerButtonUsage.TriggerButton | Oculus.Interaction.Input.ControllerButtonUsage.GripButton;

    }
    public void setRayToGrip()
    {
        ControllerSelectorRight.ControllerButtonUsage = Oculus.Interaction.Input.ControllerButtonUsage.GripButton;
        ControllerSelectorLeft.ControllerButtonUsage = Oculus.Interaction.Input.ControllerButtonUsage.GripButton;
        rayInteractorRight.MaxRayLength = .1f;
        rayInteractorLeft.MaxRayLength = .1f;
    }
}
