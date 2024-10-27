using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    private Vector3 cam;
    void Start()
    {
        cam =  player.transform.position - transform.position;
    }
    void LateUpdate()
    {
        transform.position = player.transform.position - cam;
    }
}
