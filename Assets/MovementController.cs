using System;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class MovementController : MonoBehaviour
{
    Rigidbody m_Rigidbody;
    public float m_Thrust = 20f;
    public float jump = 700f;
    public int score;
    public float rotationSpeed = 100f;
    public int all = 7;
    public Text scoreText;
    public Text wonText;
    void Start()
    {
        // Pobranie komponentu Rigidbody z GameObjectu, do którego ten skrypt jest do³¹czony
        m_Rigidbody = GetComponent<Rigidbody>();
    }


    void FixedUpdate()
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
}
