using Oculus.Interaction;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using OculusSampleFramework;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class SliderAnimationControl : MonoBehaviour
{
    public Slider slider; // Reference to the Slider UI component
    public Animator animator; // Reference to the Animator component controlling the animation
    public Animation animationPlayer;
    public AnimationClip atemkontrolle, thoraxbewegung2; // Reference to the animation clip
    public GameObject sliderObject;
    [SerializeField] private GameObject patient;

    private bool isSliderHeld = false; // Flag to indicate whether the slider is being held
    private bool isAnimationPaused = false;
    private bool sliderValueReachedTarget = false;

    private readonly float targetValue = 1;
    private float timer = 0f;
    private double sliderValue;

    [SerializeField] private RayInteractor rayInteractorRight, rayInteractorLeft;
    [SerializeField] private ChangeRayInteractorButton changeRayInteractorButton;
    [SerializeField] private EmergencyCallManagerSSL emergencyCallManagerSSL;

    private void Start()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex == 3 || currentSceneIndex == 4)
        {
            // Set the slider value to the start of the animation
            slider.value = 0f;

            animator = patient.GetComponent<Animator>();
        }
        else { Debug.Log("In CPR scene"); }
    }
    private void Update()
    {
        if (sliderValueReachedTarget == false && isSliderHeld == true )
        {
            //Debug.Log("Update: isSliderHeld "+isSliderHeld);
            float valueDifference = Mathf.Abs(targetValue - slider.value);

            // Start the timer only when the slider value is close to the target value
            if (valueDifference < 0.01f)
            {
                // Start the timer
                timer += Time.deltaTime;

                // Check if the desired duration (2 seconds) has elapsed
                if (timer >= 2f)
                {
                    // Check if the slider value is still close to the target value
                    if (valueDifference < 0.001f)
                    {
                        // Trigger the desired action
                        OnSliderValueReachedTarget();
                    }
                }
            }
            else
            {
                // Reset the timer if the slider value changes
                timer = 0f;
            }
        }
        else
        {
            // Reset the timer if the slider is not held
            timer = 0f;
        }
    }

    public void OnSliderValueChanged()
    {
        // If the slider is being held, control the animation
        if (isSliderHeld)
        {
            // Calculate the normalized value of the slider between 0 and 1
            float normalizedValue = slider.normalizedValue;

            // Calculate the time or progress of the animation based on the slider value
            float animationTime = normalizedValue * atemkontrolle.length;

            // Set the animation time or progress
            animator.Play(atemkontrolle.name, 0, animationTime);
        }
        else
        {
            PauseAnimation();
        }     
    }
    private void PauseAnimation()
    {
        // Set the animator's speed to 0 to pause the animation
        animator.speed = 0f;
        isAnimationPaused = true;
    }

    public void OnSliderPointerDown()
    {
        // Set the slider hold flag to true when the slider is pressed
        isSliderHeld = true;
    }

    public void OnSliderPointerUp()
    {
        // Set the slider hold flag to false when the slider is released
        isSliderHeld = false;
    }
    private void OnSliderValueReachedTarget()
    {
        
        // Perform the desired action when the slider value remains equal to 1 for 2 seconds
        Debug.Log("Slider value reached target for 2 seconds! " + slider.value);

        sliderObject.SetActive(false);
        sliderValueReachedTarget = true;

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex == 3 || currentSceneIndex == 4) //in SSL Scene
        {
            animator.Play("Thoraxbewegung2");
            animator.speed = 1f;
            if(emergencyCallManagerSSL.questionNumber == 5)
            {
                changeRayInteractorButton.setRaytoTrigger();
                rayInteractorRight.MaxRayLength = 5f;
                rayInteractorLeft.MaxRayLength = 5f;
            }
        }else if(currentSceneIndex == 1 || currentSceneIndex == 2) //in CPR Scene
        {
            changeRayInteractorButton.setRaytoTrigger();
            rayInteractorRight.MaxRayLength = 5f;
            rayInteractorLeft.MaxRayLength = 5f;
        }
    }
    public bool SliderValueReachedTarget()
    {
        return sliderValueReachedTarget;
    }
}