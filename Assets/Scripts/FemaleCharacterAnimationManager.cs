using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FemaleCharacterAnimationManager : MonoBehaviour
{
    private Animator anim;
    public GameObject counter;

    public GameObject controllerColliderRight, controllerColliderLeft;

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void standingToKneeling()
    {
        anim.Play("standing_to_kneeling");
    }

    //Methoden, die durch Animation Event aufgerufen werden
    public void endOfFirstAnim()
    {
        Debug.Log("Animation 1 zu Ende");
    }
    public void endOfSecondAnim()
    {
        Debug.Log("Animation 2 zu Ende");
        counter.GetComponent<MassageCounter>().endOfCardiacMassage();
    }
    public void reEnableCardiacMassage() 
    {
        controllerColliderRight.SetActive(true);
        controllerColliderLeft.SetActive(true);
    }
}
