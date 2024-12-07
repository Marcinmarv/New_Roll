using UnityEngine;

public class CatchPlayer : MonoBehaviour
{

    public Transform startPoint; // Punkt startowy

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Przenoszenie gracza do punktu startowego
            collision.gameObject.transform.position = startPoint.position;
        }
    }
}