using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class MovementController : MonoBehaviour
{
    public Transform startPoint;
    public Transform Camera;
    Rigidbody m_Rigidbody;
    public float m_Thrust = 20f;
    public float jump = 700f;
    public int score;
    public float rotationSpeed = 100f;
    public int all = 7;
    public Text scoreText;
    public Text wonText;
    Vector3 direction;
    void Start()
    {
        // Pobranie komponentu Rigidbody z GameObjectu, do którego ten skrypt jest dołączony
        m_Rigidbody = GetComponent<Rigidbody>();
    }


    void FixedUpdate()
    {
        m_Rigidbody.AddForce(direction * m_Thrust, ForceMode.Force);
        direction = Vector3.zero;
        Vector3 cameraForward = Camera.forward;
        Vector3 cameraRight = Camera.right;
        cameraForward.y = 0f;
        cameraRight.y = 0f;
        cameraForward.Normalize();
        cameraRight.Normalize();


        if (Input.GetKey(KeyCode.W))
        {
            direction += cameraForward;
        }
        if (Input.GetKey(KeyCode.S))
        {
            direction -= cameraForward;
        }
        if (Input.GetKey(KeyCode.A))
        {
            direction -= cameraRight;
        }
        if (Input.GetKey(KeyCode.D))
        {
           direction +=cameraRight;
        }
        if (Input.GetKey(KeyCode.Space))
        {
            m_Rigidbody.AddForce(Vector3.up * jump * Time.deltaTime);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("trap"))
        {
            // Je�li gracz wejdzie w kontakt z pu�apk�, wr�ci do punktu startowego
            transform.position = startPoint.position;
        }
        if (other.CompareTag("enemy"))
        {
            // Je�li gracz wejdzie w kontakt z pu�apk�, wr�ci do punktu startowego
            transform.position = startPoint.position;
        }

    }
}
/*if (Input.GetKey(KeyCode.W))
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
    private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("trap"))
    {
        // Je�li gracz wejdzie w kontakt z pu�apk�, wr�ci do punktu startowego
        transform.position = startPoint.position;
    }
*/

