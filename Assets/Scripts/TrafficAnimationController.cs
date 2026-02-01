using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrafficAnimationController : MonoBehaviour
{
    private Animator animator;
    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void StopAnimationLoop()
    {
        // Set the "Looping" parameter to false to stop the loop.
        animator.SetBool("Looping", false);
    }
}
