using UnityEngine;

public class MOveBorawski : MonoBehaviour
{
    //rêdkoœæ ruchu obiektu
public float speed = 5;
    // Prêdkoœæ obrotu obiektu
    public float rotateSpeed = 100;
    // WskaŸnik na instancjê klasê CharacterController
    private CharacterController controller;

    void Start()
    {
        // Pozyskanie wskaŸnika na instancjê klasê CharacterController
        controller = GetComponent<CharacterController>();
    }
    void Update()
    {
        // Odczytanie informacji steruj¹cych
        float h = Input.GetAxis("Horizontal");
        // Obrót obiektu
        transform.Rotate(0, h * rotateSpeed * Time.deltaTime, 0);
        if (controller != null)
        {
            // Odczytanie informacji steruj¹cych
            float v = Input.GetAxis("Vertical");
            // Pozyskanie informacji o kierunku, w jakim zwrócony jest aktualnie przód obiektu i przemno¿enie go przez si³ê oddzia³ywania przez gracza na urz¹denie steruj¹ce oraz prekoœæ obiektu
            Vector3 forward = transform.TransformDirection(Vector3.forward) * v * speed;
            // Wprawienie obiektu w ruch
            controller.SimpleMove(forward);
        }
    }
}