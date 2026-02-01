using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelRandomizer : MonoBehaviour
{
    public TextMeshProUGUI sceneText;
    public string[] sceneNames;
    public string[] displayTexts;
    private int selectedIndex;

    private void Start()
    {
        SelectRandomScene();
    }

    private void SelectRandomScene()
    {
        selectedIndex = Random.Range(0, sceneNames.Length);

        sceneText.text = displayTexts[selectedIndex];
    }

    public void LoadRandomScene()
    {
        SceneManager.LoadScene(sceneNames[selectedIndex]);
    }
}
