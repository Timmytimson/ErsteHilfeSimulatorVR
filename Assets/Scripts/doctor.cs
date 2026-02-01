using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class doctor : MonoBehaviour
{
    public GameObject doctorObj;
    private Animator anim;
    public AudioSource doctorAudio;

    [SerializeField] private MassageCounter massageCounter;

    // Start is called before the first frame update
    void Start()
    {
        anim = doctorObj.GetComponent<Animator>();
    }
    public void chooseCorrectAnim() //passende Abschluss Animation abspielen, je nachdem ob CPR oder SSL. Wird von doctor anim selbst aufgerufen
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex == 3 || currentSceneIndex == 4) //SSL
        {
            doctorAssist();
        }
        else //CPR
        {
            doctorReanim();
        }
    }
    public void doctorWalking()
    {
        anim.Play("doctorWalking");
    }
    public void doctorReanim()
    {
        anim.Play("doctorReanim");
    }
    public void doctorAssist()
    {
        anim.Play("doctorAssist");
    }
    public void playDoctorAudio()
    {
        doctorAudio.Play();
    }
    public void endCardiacMassage()
    {
        massageCounter.endOfCardiacMassage();
    }
}
