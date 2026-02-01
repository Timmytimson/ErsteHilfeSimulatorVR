using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightRandomizer : MonoBehaviour
{
    public Vector3[] rotations;
    private void Awake()
    {
        int randomIndex = Random.Range(0, rotations.Length);
        Vector3 randomRotation = rotations[randomIndex];

        transform.rotation = Quaternion.Euler(randomRotation);
    }
}
