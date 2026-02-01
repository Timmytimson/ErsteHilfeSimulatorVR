using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using Oculus.Interaction;

public class EmergencyCallManager : MonoBehaviour
{
    public List<QuestionsAndAnswers> QnA; //alle Fragen und passende Antwortmöglichkeiten
    public GameObject[] answerButtons; //Array der max. 4 Antwortbuttons
    public int currentQuestion, questionNumber;

    public GameObject CallPanel;
    public GameObject InstructionsPanel;
    public GameObject Notruf;

    public TextMeshProUGUI QuestionText;

    public AudioClip[] questionAudios;
    AudioSource audioSource;

    private static int wrongAnswers;
    [SerializeField] private GameObject howtoCanvas;

    [SerializeField] private GameObject higher_chest_physics;
    [SerializeField] private GameObject higher_chest_no_physics;
    [SerializeField] public GameObject femaleCharacter;
    [SerializeField] private Animator animFemale;
    [SerializeField] private GameObject controllerColliderRight, controllerColliderLeft;
    [SerializeField] private SliderAnimationControl sliderAnimationControl;
    [SerializeField] private GameObject sliderObject;

    [SerializeField] private RayInteractor rayInteractorRight, rayInteractorLeft;
    [SerializeField] private ChangeRayInteractorButton changeRayInteractorButton;

    [SerializeField] private TrafficAnimationController trafficAnimationController;



    private void Start()
    {
        generateQuestion();
        audioSource = GetComponent<AudioSource>();
        animFemale = femaleCharacter.GetComponent<Animator>();
        sliderObject.SetActive(false);
    }
    public void GameOver()
    {
        CallPanel.SetActive(false);
        InstructionsPanel.SetActive(true);
        Notruf.SetActive(false);

        wrongAnswers = AnswerScript.wrongAnswerCounter;

        Debug.Log($"Du hast {wrongAnswers} falsche Antworten gegeben");
    }
    public void correct()
    {
        QnA.RemoveAt(currentQuestion);
        generateQuestion();
    }
    void SetAnswer()
    {
        if(QnA.Count < 5 && QnA.Count > 2)
        {
            answerButtons[1].SetActive(false);
            answerButtons[2].SetActive(false);
            answerButtons[3].SetActive(false);
            MoveButtonToCenter();

            answerButtons[0].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = QnA[currentQuestion].Answers[0];
            answerButtons[0].GetComponent<AnswerScript>().isCorrect = true;
        }
        else if (QnA.Count < 3) //die letzten zwei Fragen ohne Bestätigung automatisch abspielen
        {
            answerButtons[1].SetActive(false);
            answerButtons[2].SetActive(false);
            answerButtons[3].SetActive(false);
            answerButtons[0].SetActive(false);
            MoveTextToCenter();
        }
        else //MultipleChoice mit 4 Antwortmöglichkeiten
        {
            for(int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].GetComponent<AnswerScript>().isCorrect = false;
                answerButtons[i].transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = QnA[currentQuestion].Answers[i];
            
                if (QnA[currentQuestion].CorrectAnswer == i+1)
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

    void PlayAudio() //passendes Audio zur Frage abspielen
    {
        if(CallPanel.activeInHierarchy && questionNumber <= 9)
        {
            Debug.Log("i= "+ questionNumber);
            audioSource.clip = questionAudios[questionNumber];
            audioSource.Play();
        }
    }
    void generateQuestion()
    {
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
    }

    public void EnableCardiacMassage()
    {
        trafficAnimationController.StopAnimationLoop();

        //"drückbaren" Brustkorb einblenden
        higher_chest_physics.SetActive(true);
        higher_chest_no_physics.SetActive(false);
        animFemale.Play("standing_to_kneeling");
        controllerColliderRight.SetActive(true);
        controllerColliderLeft.SetActive(true);
    }
    public void DisableCardiacMassage()
    {
        //während Passantin beatmet muss Spieler Pause machen--> kann den Brsutkorb kurzzeitig nicht drücken
        controllerColliderRight.SetActive(false);
        controllerColliderLeft.SetActive(false);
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
        if(questionNumber > 7)
        {
            howtoCanvas.SetActive(true);

            EnableCardiacMassage();

            //Fragen automatisch vorlesen und "weiter klicken"
            StartCoroutine(autoPlay(10));

            IEnumerator autoPlay(int secs)
            {
                yield return new WaitForSeconds(secs);
                correct();
            }
        }
    }
}
