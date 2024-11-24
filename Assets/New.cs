using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private void GetinputPosition()
    {
        if (Input.GetKey(KeyCode.W))
        {
            m_Rigidbody.AddForce(Vector3.forward * m_Thrust * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            m_Rigidbody.AddForce(-Vector3.forward * m_Thrust * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            m_Rigidbody.AddForce(-Vector3.right * m_Thrust * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D))
        {
            m_Rigidbody.AddForce(Vector3.right * m_Thrust * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.Space))
        {
            m_Rigidbody.AddForce(Vector3.up * jump * Time.deltaTime);
        }
    }
    private void UpdateCam()
    {
        transform.position = player.transform.position - cam;

    }
   /* private void CheckWin()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1 & score > 6) SceneManager.LoadScene(2);
        if (SceneManager.GetActiveScene().buildIndex == 2 & score > 1) SceneManager.LoadScene(3);
    }*/
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Rigidbody m_Rigidbody;
    public float m_Thrust = 20f;
    public float jump = 700f;
    public int score;
    public float rotationSpeed = 100f;
    //public int all = 7;
    public Text scoreText;
    public Text wonText;
    //public GameObject player;
    private Vector3 cam;
    private Transform player;
    void Start()
    {
        // Pobranie komponentu Rigidbody z GameObjectu, do którego ten skrypt jest do³¹czony
        m_Rigidbody = GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        cam = player.transform.position - transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCam();
       // CheckWin();
    }
    private void FixedUpdate()
    {
        GetinputPosition();
    }
}
