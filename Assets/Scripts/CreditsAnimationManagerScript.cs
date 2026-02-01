using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreditsAnimationManagerScript : MonoBehaviour
{
    private Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void lightOutAnim()
    {
        anim.Play("turnPanelBlack");
    }
}
