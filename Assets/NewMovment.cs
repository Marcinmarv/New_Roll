using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Internal;


public class NewMovment : MonoBehaviour
{
    [Header("References")]
    private CharacterController controller;
    [SerializeField] private Transform camera;

    [Header("Movement Settings")]
    [SerializeField] private float walkSpead = 20f;
    [SerializeField] private float turningSpeed = 20f;


    [Header("Input")]
    private float moveInput;
    private float turnInput;
    private void InputManagment()
    {
        moveInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        InputManagment();
        Movment();
    }
    private void GroundMovemnt()
    {
        Vector3 move = new Vector3(turnInput, 0, moveInput);
        move = transform.TransformDirection(move);
        move.y = 0;
        move *= walkSpead;
        controller.Move(move * Time.deltaTime);
    }
    private void Turn()
    {
        if (Mathf.Abs(turnInput) > 0 || Mathf.Abs(moveInput) > 0)
        {
            Vector3 currnetLookDirection = camera.forward;
            currnetLookDirection.y = 0;
            Quaternion targetRotation = Quaternion.LookRotation(currnetLookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * turningSpeed);
        }
    }
    private void Movment()
    {
        GroundMovemnt();
        Turn();
    }
}
