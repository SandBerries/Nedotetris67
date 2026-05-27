using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.PlasticSCM.Editor.WebApi;
using Unity.VisualScripting;
using UnityEngine;

public class LevelTimer : MonoBehaviour
{
    public float levelTime;

    public TextMeshProUGUI timerText;
    public GameObject timeOverPanel;
    private float currentTime;
    private bool ended = false;
    public TextMeshProUGUI timerOverText;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1f;
        currentTime = levelTime;
        timeOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (ended) return;
        currentTime -= Time.deltaTime;
        if (currentTime <= 0) 
        {
        currentTime = 0;
            EndGame();
        }
        int t = Mathf.CeilToInt(currentTime);
        timerText.text = "Time: " + t;
    }



    void EndGame()
    {
        ended = true;
        timeOverPanel.SetActive(true);
        Time.timeScale = 0f;
       // int score = ModeManager.instance.score;
        timerOverText.text = "Round is over" ;

    }
}







