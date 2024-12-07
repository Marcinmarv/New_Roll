using UnityEngine;

public class enemy : MonoBehaviour
{
    public Transform player; // Referencja do gracza
    public float speed = 2f; // Prêdkoœæ ruchu przeciwnika
    public float gravity = 9.81f; // Si³a grawitacji
    private Vector3 moveDirection = Vector3.zero;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            Debug.LogError("Brak komponentu CharacterController!");
        }
    }

    void Update()
    {
        if (player != null && controller != null)
        {
            // Kierunek w stronê gracza
            Vector3 direction = (player.position - transform.position).normalized;

            // Ruch w poziomie
            moveDirection = new Vector3(direction.x * speed, moveDirection.y, direction.z * speed);

            // Dodanie grawitacji
            moveDirection.y -= gravity * Time.deltaTime;

            // Poruszanie przeciwnikiem
            controller.Move(moveDirection * Time.deltaTime);
        }
    }
}
