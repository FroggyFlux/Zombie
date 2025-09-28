using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerController player;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
    }

    void Update()
    {
        
    }

    public void GameOver()
    {
        player.animator.SetTrigger("Dead");
        player.playerInput.enabled = false;
    }
}
