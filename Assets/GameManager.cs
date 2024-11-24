using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    public GameObject[] collectibles;
    //public int maxScore;
    public int maxScore;
    public Text scoreText;
    public Text WonText;
    public GameObject player = GameObject.FindGameObjectWithTag("Player");

    private void UpdateScoreText(Collider other)
    {
        scoreText.text = "Score " + other.gameObject.GetComponent<NewMonoBehaviourScript>().score;
    }
    void Start()
    {
        collectibles = GameObject.FindGameObjectsWithTag("Coin");
        maxScore = collectibles.Length;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<NewMonoBehaviourScript>().score == maxScore) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

}
    
    
