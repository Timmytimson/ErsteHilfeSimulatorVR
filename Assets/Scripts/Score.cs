using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Score : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    public MassageCounter counterScript;
    public CardiacMassageManager cardiacMassageScript;
    public Timer timerScript;

    private static int wrongAnswers;

    float totalPushes;
    float correctPushes;
    float accuracy;
    string eightyPercent = "Herzlichen Glückwunsch! Du hast sehr gute Arbeit geleistet! Der Patient hat sehr gute Chancen wieder komplett gesund zu werden! Du hast sein Leben gerettet!";
    string sixtyPercent = "Dank deiner Hilfe hat der Patient gute Chancen wieder ganz gesund zu werden! Du hast sein Leben gerettet!";
    string fourtyPercent = "Du hast keine Scheu gezeigt und mit der Wiederbelebung begonnen. Achte darauf den Rhythmus einzuhalten, so kannst du dem Patienten noch effektiver helfen! Probiere es doch gleich nochmal aus!";
    string failText = "Du konntest dem Rhythmus leider nicht ausreichend folgen. Kein Problem, probiere es doch gleich nochmal aus!";
    string resultText;
    public void showScore()
    {
        wrongAnswers = AnswerScript.wrongAnswerCounter;

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex == 1 || currentSceneIndex == 2)
        {
            totalPushes = counterScript._totalCount;
            correctPushes = cardiacMassageScript.correctRhythmCounter + 1; //+1, weil einer ist wegen Warten auf zweite Runde immer falsch
            accuracy = 100/totalPushes*correctPushes;
            if(accuracy >= 80)
            {
                resultText = eightyPercent;
            }
            else if (accuracy >= 60)
            {
                resultText = sixtyPercent;
            }
            else if (accuracy >= 40)
            {
                resultText = fourtyPercent;
            }
            else
            {
                resultText = failText;
            }
            scoreText.text = $"<b>Zeit:</b> {timerScript.timerText.text }\n" + $"<b>Falsche Antworten beim Notruf:</b> {wrongAnswers}\n" + $"<b>Genauigkeit:</b> {accuracy.ToString("0.00")} %\n" + $"{resultText}";
            timerScript.endTimer();
        }
        else //SSL Scenes
        {
            scoreText.text = $"<b>Zeit:</b> {timerScript.timerText.text}\n" + $"<b>Falsche Antworten beim Notruf:</b> {wrongAnswers}\n" + "Herzlichen Glückwunsch! Du hast sehr gute Arbeit geleistet! Der Patient hat sehr gute Chancen wieder komplett gesund zu werden! Du hast sein Leben gerettet!";

            timerScript.endTimer();
        }
    }
}
