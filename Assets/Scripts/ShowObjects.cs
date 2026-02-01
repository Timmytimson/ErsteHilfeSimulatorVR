using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowObjects : MonoBehaviour
{
    public GameObject obj1;

    public void showObject()
    {
        obj1.SetActive(true); // false to hide, true to show
    }
}
