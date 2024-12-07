using System;
using UnityEngine;
using UnityEngine.SceneManagement;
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
        cameraTransform.position = player.transform.position - cam;
    }

    Rigidbody m_Rigidbody;
    public float m_Thrust = 20f;
    public float jump = 700f;
    public int score;
    public float rotationSpeed = 100f;
   // public Text scoreText;
   // public Text wonText;
    

    private Vector3 cam;  
    private Transform player;

    public Camera mainCamera;
    private Transform cameraTransform;

    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        cameraTransform = mainCamera.transform;
        cam = player.transform.position - mainCamera.transform.position;
    }

    void Update()
    {
        UpdateCam();
    }

    private void FixedUpdate()
    {
        GetinputPosition();
    }
}
