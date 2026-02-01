using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MassageCounter : MonoBehaviour
{
    public TextMeshProUGUI displayCounter, smartphoneDisplayText;
    public Animator animWoman, animLight, animAmbulance, animDoctor;
    public GameObject counterPanel, instructionsPanel, howtoImg;
    public AudioSource stayingAliveAudio, ambulanceAudio, instructionsAudio, instructionsAudio2;

    [SerializeField] private EmergencyCallManager emergencyCallManager;

    int _pushCounter;

    public int _totalCount;
    public void count()
    {
        counterPanel.SetActive(true);
        _pushCounter++;
        _totalCount++;
        displayCounter.text = $"{_pushCounter}/30";
        if(_pushCounter >= 30)
        {
            displayCounter.text = "Zwei Mal beatmen lassen - dann weiter drücken";
            VentilationInstructions();
            _pushCounter = 0;
        }
        if(_totalCount == 53)
        {
            animAmbulance.Play("ambulance");
            ambulanceAudio.Play();
        }
        if(_totalCount >= 60)
        {
            displayCounter.text = "Zwei Mal beatmen lassen";
            VentilationInstructions();
            animDoctor.Play("doctorWalking");           
        }
    }

    public void VentilationInstructions()
    {
        emergencyCallManager.DisableCardiacMassage();
        if(_totalCount < 60)
        {
            instructionsAudio.Play();
            smartphoneDisplayText.text = "Sie haben nun 30 Mal gedrückt. Jetzt beatmet die weitere Ersthelferin 2 Mal und danach drücken Sie unverzüglich weiter.";
            StartCoroutine(ExecuteAfterDelay(8));
        }
        else
        {
            instructionsAudio2.Play();
            smartphoneDisplayText.text = "Jetzt erneut 2 Mal beatmen";
            StartCoroutine(ExecuteAfterDelay(3));
        }

        IEnumerator ExecuteAfterDelay(int secs)
        {
            yield return new WaitForSeconds(secs);

            if(_totalCount < 60)
            {
                animWoman.Play("first_rescue_breathing");
            }
            else
            {
                animWoman.Play("second_rescue_breathing");
            }
        }
    }

    public void endOfCardiacMassage()
    {
        counterPanel.SetActive(false);
        instructionsPanel.SetActive(false);
        howtoImg.SetActive(false);
        stayingAliveAudio.Stop();
        animLight.enabled = false;
    }
}
