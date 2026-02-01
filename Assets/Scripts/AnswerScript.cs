using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AnswerScript : MonoBehaviour
{
    public bool isCorrect = false;
    public EmergencyCallManager emergencyCallManager;
    public EmergencyCallManagerSSL emergencyCallManagerSSL;
    public GameObject Button;
    public static int wrongAnswerCounter = 0;

    //wird von den Buttons OnClick() auf dem Canvas_emergency_call aufgerufen
    public void Answer()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (isCorrect)
        {
            if (currentSceneIndex == 1 || currentSceneIndex == 2)
            {
                emergencyCallManager.correct();
            }
            else if (currentSceneIndex == 3 || currentSceneIndex == 4)
            {
                Debug.Log("ECM SSL");
                emergencyCallManagerSSL.correct();
            }
            else { Debug.Log("keine gültige Szene"); }
        }
        else
        {
            changeColor();
            wrongAnswerCounter++;
        }
    }
    public void changeColor()
    {
        Button.GetComponent<Image>().color = Color.red;
    }
}
