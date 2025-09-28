using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClockSystem : MonoBehaviour
{
    public Text clockText;
    public float maxTime = 300;
    public float remainingTime = 300;
    GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }


    void Update()
    {
        if (remainingTime > maxTime)
        {
            remainingTime = maxTime;
        }

        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
        }

        else if (remainingTime <= 0)
        {
            remainingTime = 0;
            gameManager.GameOver();
        }

        if (remainingTime < 11)
        {
            clockText.color = Color.red;
        }
        else
        {
            clockText.color = Color.white;
        }

        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        clockText.text = string.Format("{0:00} : {1:00}", minutes, seconds);

    }


}
