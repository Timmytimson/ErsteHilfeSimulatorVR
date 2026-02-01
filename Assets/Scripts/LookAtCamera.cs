using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    public GameObject PlayerCamera;

    void Update()
    {
        transform.LookAt(PlayerCamera.transform);
    }
}

