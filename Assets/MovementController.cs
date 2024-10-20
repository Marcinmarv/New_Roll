using System;
using UnityEngine;

public class MovementController : MonoBehaviour
{
    Rigidbody m_Rigidbody;
    public float m_Thrust = 20f;
    public int score;
    public float rotationSpeed = 100f;
    public int all = 7;
    
    void Start()
    {
        // Pobranie komponentu Rigidbody z GameObjectu, do którego ten skrypt jest do³¹czony
        m_Rigidbody = GetComponent<Rigidbody>();
    }


    void Update()
    {
        // Ruch do przodu (W)
        if (Input.GetKey(KeyCode.W))
        {
            m_Rigidbody.AddForce(Vector3.forward * m_Thrust * Time.deltaTime);
        }
        // Ruch do ty³u (S)
        if (Input.GetKey(KeyCode.S))
        {
            m_Rigidbody.AddForce(-Vector3.forward * m_Thrust * Time.deltaTime);
        }
        // Ruch w lewo (A)
        if (Input.GetKey(KeyCode.A))
        {
            m_Rigidbody.AddForce(-Vector3.right * m_Thrust * Time.deltaTime);
        }
        // Ruch w prawo (D)
        if (Input.GetKey(KeyCode.D))
        {
            m_Rigidbody.AddForce(Vector3.right * m_Thrust * Time.deltaTime);
        }
    }
}
