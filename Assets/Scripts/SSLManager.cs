using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SSLManager : MonoBehaviour
{
    [SerializeField] private GameObject patient;
    [SerializeField] private Animator animPatient;
    [SerializeField] private AudioSource breathing;
    [SerializeField] private AudioSource ambulanceAudio;
    [SerializeField] private GameObject ambulance;
    [SerializeField] private Animator amulanceAnim;
    [SerializeField] private SliderAnimationControl sliderAnimationControl;

    // Start is called before the first frame update
    void Start()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex == 3 || currentSceneIndex == 4)
        {
            animPatient = patient.GetComponent<Animator>();
            animPatient.Play("Thoraxbewegung");
            breathing.Play();
        }
        else { Debug.Log("In CPR scene"); }
    }

    // Update is called once per frame
    void Update()
    {
        //startThoraxanim2();
    }
    public void endGame()
    {
        StartCoroutine(autoPlay(5));

        IEnumerator autoPlay(int secs)
        {
            yield return new WaitForSeconds(secs);

            animPatient.Play("SSLThoraxbewegung");
            amulanceAnim.Play("ambulance");
            ambulanceAudio.Play();
        }
    }
}
