using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

public class Collectible : MonoBehaviour
{
    public event Action pickUpEvent;
    public AudioSource CoinCollect;
    public float rotationSpeed = 100f;
    public Vector3 rotationSide = Vector3.right;
    void Opoznienie()
    {
        Invoke(nameof(off), 1.0f);
        gameObject.GetComponent<MeshRenderer>().enabled = false;
        gameObject.GetComponent<Collider>().enabled = false;
    }

    void off()
    {
        gameObject.SetActive(false);
    }
    void Start()
    {
        CoinCollect = GetComponent<AudioSource>();

    }
    void Update()
    {
        transform.Rotate(rotationSide * rotationSpeed * Time.deltaTime);
    }
    void OnTriggerEnter(Collider other)
    {
        CoinCollect.Play();
        other.gameObject.GetComponent<NewMonoBehaviourScript>().score += 1;
        pickUpEvent?.Invoke();
        //gameObject.SetActive(false);
        Opoznienie();
        other.gameObject.GetComponent<NewMonoBehaviourScript>().scoreText.text = "Score:" + other.gameObject.GetComponent<NewMonoBehaviourScript>().score;
        //Debug.Log("Zdoby³eœ punk!" + " Twój wynik: " + other.gameObject.GetComponent<MovementController>().score);
        /*  if (other.gameObject.GetComponent<MovementController>().score == other.gameObject.GetComponent<MovementController>().all){
              other.gameObject.GetComponent<MovementController>().wonText.text = "Gratulacje!";

              SceneManager.LoadScene("Level2");
          }
          */
        
    }

    /* void OnCollisionEnter(Collision collision)
     {
         collision.gameObject.GetComponent<MovementController>().score += 1;
         gameObject.SetActive(false);
     }*/
}// do invoke nowy parametr by byla zaladowana
