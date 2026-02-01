using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SSLAnimationManager : MonoBehaviour
{
    //public Slider slider; // Reference to the Slider UI component
    public Animator animator; // Reference to the Animator component controlling the animation
    public GameObject[] sliderCanvas; // Array of sliders controlling different animation sections
    public Slider[] sliders;

    private bool isSliderHeld = false; // Flag to indicate whether the slider is being held
    private float targetDuration = 2f; // Duration for reaching the target value
    private float valueComparisonThreshold = 0.001f; // Threshold for comparing slider values
    private int activeSliderIndex = 0; // Index of the currently active slider

    public AnimationClip animationClip; // Reference to the desired animation clip
    private Slider activeSlider;

    private bool isAnimationPaused = false;
    public bool sliderValueReachedTarget = false;
    private float timeAtTarget = 0f;

    public int sliderCounter = 8;

    [SerializeField] private EmergencyCallManagerSSL emergencyCallManagerSSL;
    [SerializeField] private SSLManager sslManager;


    private void Start()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex == 3 || currentSceneIndex == 4)
        {
            // Set the slider value to the start of the animation
            activeSlider = sliders[activeSliderIndex];
            activeSlider.value = 0f;
        }
        else { Debug.Log("In CPR scene"); }

    }
    private void Update()
    {
        if (isSliderHeld)
        {
            if (Mathf.Abs(activeSlider.value - activeSlider.maxValue) <= valueComparisonThreshold)
            {
                if (Time.time - timeAtTarget >= targetDuration)
                {
                    OnSliderValueReachedTarget();
                }
            }
            else
            {
                // Slider value is not at the target
                timeAtTarget = Time.time;
            }
        }
    }

    public void OnSliderValueChanged()
    {
        if (isSliderHeld)
        {
            // Control the animation based on the slider value
            // Calculate the animation progress based on the slider value
            float progress = activeSlider.value / activeSlider.maxValue;

            // Calculate the start and end frames of the current animation section
            int startFrame = activeSliderIndex * 90;
            int endFrame = startFrame + 89; // 90 frames, inclusive

            // Calculate the total number of frames in the animation clip
            int totalFrames = Mathf.RoundToInt(animationClip.length * animationClip.frameRate);

            // Calculate the frame at the current progress
            int currentFrame = Mathf.RoundToInt(Mathf.Lerp(startFrame, endFrame, progress));

            // Calculate the animation time based on the current frame and total frames
            float animationTime = (float)currentFrame / totalFrames;

            // Set the animation time
            animator.Play(animationClip.name, 0, animationTime);
        }
        else
        {
            // Slider is not being held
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
        // Perform the desired action when the slider value remains at the target for 2 seconds
        Debug.Log("Slider value reached target for 2 seconds! Active Slider Index: " + activeSliderIndex);

        sliderValueReachedTarget = true;
        // Hide the current slider
        sliderCanvas[activeSliderIndex].SetActive(false);

        // Increment the active slider index
        activeSliderIndex++;

        // Check if there are more sliders
        if (activeSliderIndex < sliderCanvas.Length)
        {
            // Show the next slider
            sliderCanvas[activeSliderIndex].SetActive(true);
            activeSlider = sliders[activeSliderIndex];
            sliderValueReachedTarget = false;
            emergencyCallManagerSSL.correct();
        }
        else
        {
            // All sliders have been completed, disable animation control
            Debug.Log("All sliders have been completed");
            isSliderHeld = false;
            emergencyCallManagerSSL.playLastTwoQsWithoutSlider();            
        }
    }
    public bool SliderValueReachedTarget()
    {
        //Counter Variable um 1 erhöhen
        sliderCounter++;
        return sliderValueReachedTarget;
    }
}