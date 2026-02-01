using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideObjects : MonoBehaviour
{
    public GameObject obj1;
    public void hideObject()
    {
        obj1.SetActive(false);
    }
}