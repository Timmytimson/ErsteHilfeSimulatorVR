using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Oculus;

public class ControllerVibration : MonoBehaviour
{
    public void startVibration()
    {
        OVRInput.SetControllerVibration(1, 0.5f, OVRInput.Controller.RTouch);
        OVRInput.SetControllerVibration(1, 0.5f, OVRInput.Controller.LTouch);
    }
    public void endVibration()
    {
        OVRInput.SetControllerVibration(0, 0, OVRInput.Controller.RTouch);
        OVRInput.SetControllerVibration(0, 0, OVRInput.Controller.LTouch);
    }
}
