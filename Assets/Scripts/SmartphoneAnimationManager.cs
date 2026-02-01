using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmartphoneAnimationManager : MonoBehaviour
{
    private Animator anim;
    public Animator hologramAnimator;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void rotateSmartphone()
    {
        anim.Play("smartphoneToHologram");
    }
    public void startHologram()
    {
        hologramAnimator.Play("hologramRays");
    }
}
