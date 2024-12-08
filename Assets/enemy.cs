using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    public float gravity = 9.81f;
    private Vector3 moveDirection = Vector3.zero;
    private CharacterController controller;
    private Vector3 startPosition;
    private Quaternion startRotation;

    public static event Action EnemyTouchedPlayer;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EnemyTouchedPlayer?.Invoke();
        }
    }

    void OnEnable()
    {
        EnemyTouchedPlayer += ReturnToStartPosition;
    }

    void OnDisable()
    {
        EnemyTouchedPlayer -= ReturnToStartPosition;
    }

    void Update()
    {
        if (player != null && controller != null)
        {
            Vector3 direction = (player.position - transform.position).normalized;
            moveDirection = new Vector3(direction.x * speed, moveDirection.y, direction.z * speed);
            moveDirection.y -= gravity * Time.deltaTime;
            controller.Move(moveDirection * Time.deltaTime);
        }
    }

    private void ReturnToStartPosition()
    {
        if (controller != null)
        {
            controller.enabled = false;
        }

        transform.position = startPosition;
        transform.rotation = startRotation;
        moveDirection = Vector3.zero;

        if (controller != null)
        {
            controller.enabled = true;
        }
    }
}
