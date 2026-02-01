using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Diagnostics;
using System;
using TMPro;
public class CardiacMassageManager : MonoBehaviour
{
    Animator anim;
    public TextMeshProUGUI displayFeedback;

    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
    }

    bool songIsPlaying = false;
    public void checkCardiacMassage() //aufgerufen durch OnPressed() von higher_chest_physics (patient)
    {
        //start Staying Alive
        if(songIsPlaying == false)
        {
            AudioSource audio = GetComponent<AudioSource>();
            audio.Play();
            songIsPlaying = true;
        }
        else //wenn Song schon spielt
        {
            UnityEngine.Debug.Log("Song spielt schon");
        }

        anim.Play("pulsatingLight");

        getTimeDifference();
        rhythmChecker();
    }

    double oldTime;
    double deltaTime;
    public int correctRhythmCounter;
    public double getTimeDifference()
    {
        deltaTime = DateTime.Now.TimeOfDay.TotalMilliseconds - oldTime;
        oldTime = DateTime.Now.TimeOfDay.TotalMilliseconds;
        return deltaTime;
    }
    public void rhythmChecker()
    {
        if(deltaTime >= 500 && deltaTime <= 600)
        {
            correctRhythmCounter++;
            displayFeedback.text = "Korrekter Rhythmus";
        }
        else if (deltaTime < 500)
        {
            displayFeedback.text = "zu schnell";
        }
        else
        {
            displayFeedback.text = "zu langsam";
        }
    }
}
