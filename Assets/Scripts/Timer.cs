using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    private float startTime;
    private bool stopTimer = false;

    // Start is called before the first frame update
    void Start()
    {
        startTime = Time.time - startTime;
    }

    // Update is called once per frame
    void Update()
    {
        if(stopTimer == false)
        {
            float t = Time.time - startTime;

            string minutes = ((int)t / 60).ToString();
            string seconds = (t % 60).ToString("N1");

            timerText.text = minutes + ":" + seconds; 
        }
    }
    public void endTimer()
    {
        stopTimer = true;
    }
}
