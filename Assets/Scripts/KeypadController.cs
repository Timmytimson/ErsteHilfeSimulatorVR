using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Events;
using System;

public class KeypadController : MonoBehaviour
{
    public List<int> correctNumber = new List<int>();
    private List<int> inputNumberList = new List<int>();
    [SerializeField] private TextMeshProUGUI numberDisplay;
    [SerializeField] private float resetTime = 2f;
    [SerializeField] private string successText;
    [Space(5f)]
    [Header("Keypad Entry Events")]
    public UnityEvent onCorrectNumber;
    public UnityEvent onIncorrectNumber;

    public bool allowMultipleActivations = false;
    private bool hasUsedCorrectNumber = false;
    public bool HasUsedCorrectNumber { get { return hasUsedCorrectNumber; } }

    public void UserNumberEntry(int selectedNum)
    {
        if (inputNumberList.Count > 5)
            return;
        inputNumberList.Add(selectedNum);

        UpdateDisplay();
    }
    
    public void CheckNumber()
    {
        for(int i = 0; i < correctNumber.Count; i++)
        {
            if (inputNumberList[i] != correctNumber[i])
            {
                IncorrectNumber();
                return;
            }
        }
        if(inputNumberList.Count == 3)
        {
            CorrectNumberGiven();
        }
        else
        {
            IncorrectNumber();
        }
    }

    private void CorrectNumberGiven()
    {
        if(allowMultipleActivations)
        {
            onCorrectNumber.Invoke();
            numberDisplay.text = successText;
            StartCoroutine(ResetKeycode());
        }
        else if (!allowMultipleActivations && !hasUsedCorrectNumber)
        {
            onCorrectNumber.Invoke();
            hasUsedCorrectNumber = true;
            numberDisplay.text = successText;
        }
    }

    private void IncorrectNumber()
    {
        onIncorrectNumber.Invoke();
        StartCoroutine(ResetKeycode());
    }

    private void UpdateDisplay()
    {
        numberDisplay.text = null;
        for(int i = 0; i < inputNumberList.Count; i++)
        {
            numberDisplay.text += inputNumberList[i];
        }
    }
    public void DeleteEntry()
    {
        if (inputNumberList.Count <= 0)
            return;

        var listposition = inputNumberList.Count - 1;
        inputNumberList.RemoveAt(listposition);

        UpdateDisplay();
    }
    IEnumerator ResetKeycode()
    {
        yield return new WaitForSeconds(resetTime);

        inputNumberList.Clear();
        numberDisplay.text = "";
    }
}
