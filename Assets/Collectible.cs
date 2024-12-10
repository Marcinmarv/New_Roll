using System;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public event Action pickUpEvent;
    public AudioSource CoinCollect;
    public float rotationSpeed = 100f;
    public Vector3 rotationSide = Vector3.up;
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
        
        transform.Rotate(rotationSide * rotationSpeed * Time.deltaTime, Space.Self);
    }
    void OnTriggerEnter(Collider other)
    {
        AudioSource.PlayClipAtPoint(CoinCollect.clip, transform.position);
        other.gameObject.GetComponent<NewMonoBehaviourScript>().score += 1;
        pickUpEvent?.Invoke();
        Opoznienie();
       // other.gameObject.GetComponent<NewMonoBehaviourScript>().scoreText.text = "Zosta³o" + other.gameObject.GetComponent<NewMonoBehaviourScript>().score;
       
    }
}
