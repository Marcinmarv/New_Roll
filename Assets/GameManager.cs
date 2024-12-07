using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;



public class GameManager : MonoBehaviour
{
    public GameObject[] collectibles;
    public int maxScore;
    public Text scoreText;
    public Text WonText;
    public int rest;
    public GameObject player;
    void Opoznienie()
    {
        Invoke(nameof(nextlevel), 6.0f);
        
    }
    private void nextlevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    private void UpdateScoreText()
    {
        rest = maxScore - player.GetComponent<NewMonoBehaviourScript>().score;
        scoreText.text = "Left: " + rest;
    }
    
    void Start()
    {
       
        collectibles = GameObject.FindGameObjectsWithTag("Coin");
        player = GameObject.FindGameObjectWithTag("Player");
        maxScore = collectibles.Length;
        foreach (var collectible in collectibles)
        {
            var collectibleScript = collectible.GetComponent<Collectible>();
            collectibleScript.pickUpEvent += UpdateScoreText;
        }
        rest = maxScore - player.GetComponent<NewMonoBehaviourScript>().score;
        scoreText.text = "Left: " + rest;
    }
    void Update()
    {

        if (player.GetComponent<NewMonoBehaviourScript>().score == maxScore)
        {
            WonText.text = "Gratulacje! Poziom ukoñczony!";
            Opoznienie();
        }
    }
}


