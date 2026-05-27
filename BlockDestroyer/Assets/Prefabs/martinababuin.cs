using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class martinababuin : MonoBehaviour
{

    public martinababuin instance;
    public TextMeshProUGUI scoreText;
    public GameObject gameoverText;

    public int score;
    public bool gameOver;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        

    }

    public void AddScore(int amount)
    {
        //score += amount;
        //UpdateScoreUI();
    }

}
