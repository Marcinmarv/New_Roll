using UnityEngine;

public class Collectible : MonoBehaviour
{
    public float rotationSpeed = 100f;
    public Vector3 rotationSide = Vector3.right;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(rotationSide * rotationSpeed * Time.deltaTime);
    }
    void OnTriggerEnter(Collider other)
    {
        other.gameObject.GetComponent<MovementController>().score += 1;
        gameObject.SetActive(false);
        Debug.Log("Zdoby³eœ punk!" + " Twój wynik: " + other.gameObject.GetComponent<MovementController>().score);
        if(other.gameObject.GetComponent<MovementController>().score == other.gameObject.GetComponent<MovementController>().all){
            Debug.Log("Wszystkie!");
        }
    }

    /* void OnCollisionEnter(Collision collision)
     {
         collision.gameObject.GetComponent<MovementController>().score += 1;
         gameObject.SetActive(false);
     }*/
}
