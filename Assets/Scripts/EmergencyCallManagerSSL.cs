using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.SceneManagement;
using Oculus.Interaction;

public class EmergencyCallManagerSSL : MonoBehaviour
{
    public List<QuestionsAndAnswers> QnA;
    public GameObject[] answerButtons;
    public int currentQuestion, questionNumber;

    public GameObject CallPanel;
    public GameObject InstructionsPanel;
    public GameObject Notruf;

    public TextMeshProUGUI QuestionText;

    public AudioClip[] questionAudios;
    AudioSource audioSource;

    private static int wrongAnswers;
    [SerializeField] private GameObject howtoCanvas;

    [SerializeField] public GameObject femaleCharacter;

    [SerializeField] private SliderAnimationControl sliderAnimationControl;
    [SerializeField] private GameObject sliderObject;
    [SerializeField] private SSLManager sslManager;
    [SerializeField] private SSLAnimationManager sSLAnimationManager;
    [SerializeField] private GameObject firstSlider;

    [SerializeField] private ChangeRayInteractorButton changeRayInteractorButton;

    [SerializeField] private TrafficAnimationController trafficAnimationController;


    private bool flag = false;


    private void Start()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex == 3 || currentSceneIndex == 4)
        {
            generateQuestion();
            audioSource = GetComponent<AudioSource>();
            sliderObject.SetActive(false);
        }
        else { Debug.Log("In CPR scene"); }
    }
    public void GameOver()
    {
        wrongAnswers = AnswerScript.wrongAnswerCounter;

        Debug.Log($"Du hast {wrongAnswers} falsche Antworten gegeben");
        sslManager.endGame();
    }
    public void correct()
    {
        QnA.RemoveAt(currentQuestion);
        generateQuestion();
        Debug.Log(QnA.Count);
    }
    void SetAnswer()
    {
        if (QnA.Count == 11)
        {
            answerButtons[1].SetActive(false);
            answerButtons[2].SetActive(false);
            answerButtons[3].SetActive(false);
            MoveButtonToCenter();

            answerButtons[0].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = QnA[currentQuestion].Answers[0];
            answerButtons[0].GetComponent<AnswerScript>().isCorrect = true;
        }
        if (QnA.Count < 11) //die letzten 10 Fragen ohne Bestätigung automatisch abspielen
        {
            answerButtons[1].SetActive(false);
            answerButtons[2].SetActive(false);
            answerButtons[3].SetActive(false);
            answerButtons[0].SetActive(false);
            MoveTextToCenter();
        }
        else //MultipleChoice mit 4 Antwortmöglichkeiten
        {
            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].GetComponent<AnswerScript>().isCorrect = false;
                answerButtons[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = QnA[currentQuestion].Answers[i];

                if (QnA[currentQuestion].CorrectAnswer == i + 1)
                {
                    answerButtons[i].GetComponent<AnswerScript>().isCorrect = true;
                }
            }
        }
    }

    private void MoveTextToCenter() //nur noch Textausgabe, keine AnswerButtons mehr--> Text soll zentriert sein
    {
        var questionText = QuestionText.GetComponent<RectTransform>();
        questionText.localPosition = new Vector3(0.012f, -0.5f, 0);
    }

    public void MoveButtonToCenter() //nur eine Antwortmöglichkeit--> Button soll zentriert sein
    {
        var questionText = QuestionText.GetComponent<RectTransform>();
        questionText.localPosition = new Vector3(0.012f, -0.2f, 0);

        var firstButton = answerButtons[0].GetComponent<RectTransform>();
        firstButton.localPosition = new Vector3(0, -0.2f, 0);
        firstButton.sizeDelta = new Vector2(1.83f, 0.3f);
    }

    void PlayAudio()
    {
        if (CallPanel.activeInHierarchy && questionNumber <= 16)
        {
            audioSource.clip = questionAudios[questionNumber];
            audioSource.Play();
        }
    }

    void generateQuestion()
    {
        if (QnA.Count > 0)
            PlayAudio();

        ++questionNumber;
        CheckBreathing();

        foreach (GameObject button in answerButtons)
        {
            button.GetComponent<Image>().color = Color.white;

        }

        if (QnA.Count > 0)
        {
            currentQuestion = 0;
            QuestionText.text = QnA[currentQuestion].Question;

            SetAnswer();
        }
        else
        {
            Debug.Log("Out of Questions");
            
            GameOver();
        }

        ShowHowToCanvas();
        playQuestionWhenSliderReachedTarged();
    }

    void CheckBreathing() //Atemkontrolle
    {
        if (questionNumber == 5)
        {
            sliderObject.SetActive(true);
            //Spielender muss Grip-Taste benutzen, um den Slider zu bewegen & max. 10 cm weit entfernt sein
            changeRayInteractorButton.setRayToGrip();
        }
    }
    void ShowHowToCanvas()
    {
        if (questionNumber == 7)
        {
            howtoCanvas.SetActive(true);

            //Fragen automatisch vorlesen und "weiter klicken"
            StartCoroutine(autoPlay(10));

            IEnumerator autoPlay(int secs)
            {
                yield return new WaitForSeconds(secs);
                correct();
            }
        }
    }
    void playQuestionWhenSliderReachedTarged()
    {
        if (questionNumber > 7)
        {
            changeRayInteractorButton.setRayToGrip();

            if (flag == false)
            {
                //Erster Slider zur SSL anim
                firstSlider.SetActive(true);
                if (sSLAnimationManager.sliderValueReachedTarget == true)
                {
                    firstSlider.SetActive(false);
                }
            }
            flag = true;
        }
    }
    public void playLastTwoQsWithoutSlider()
    {
        if (QnA.Count < 1)
        {
            GameOver();
        }
        else
        {
            //damit die letzten 2 Fragen automatisch abgespielt werden und das GameOver aufgerufen wird
            StartCoroutine(autoPlay(10));
            StartCoroutine(autoPlay(20));
            trafficAnimationController.StopAnimationLoop();

            StartCoroutine(autoPlay(30));

            IEnumerator autoPlay(int secs)
            {
                yield return new WaitForSeconds(secs);
                correct();
            }
        }
    }
}
