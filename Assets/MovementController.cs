using System;
using UnityEngine;

public class MovementController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    Rigidbody m_Rigidbody;
    public float m_Thrust = 20f;

    void Start()
    {
        //Fetch the Rigidbody from the GameObject with this script attached
        m_Rigidbody = GetComponent<Rigidbody>();
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            m_Rigidbody.AddForce(Vector3.forward * m_Thrust);
        }
        if (Input.GetKey(KeyCode.S))
        {
            m_Rigidbody.AddForce(-Vector3.forward * m_Thrust );
        }
        if (Input.GetKey(KeyCode.A))
        {
            m_Rigidbody.AddForce(-Vector3.right * m_Thrust );
        }
        if (Input.GetKey(KeyCode.D))
        {
            m_Rigidbody.AddForce(Vector3.right * m_Thrust );
        }

    }
}
