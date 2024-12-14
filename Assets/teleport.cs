using UnityEngine;

public class CatchPlayer : MonoBehaviour
{

    public Transform startPoint;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.transform.position = startPoint.position;
        }
    }
}