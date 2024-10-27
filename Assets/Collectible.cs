using UnityEngine;

public class Collectible : MonoBehaviour
{
  

    public float rotationSpeed = 100f;
    public Vector3 rotationSide = Vector3.right;
    void Start()
    {
        
    }
    void Update()
    {
        transform.Rotate(rotationSide * rotationSpeed * Time.deltaTime);
    }
    void OnTriggerEnter(Collider other)
    {
        other.gameObject.GetComponent<MovementController>().score += 1;
        gameObject.SetActive(false);
        other.gameObject.GetComponent<MovementController>().scoreText.text = "Score:" + other.gameObject.GetComponent<MovementController>().score;
        //Debug.Log("Zdoby³eœ punk!" + " Twój wynik: " + other.gameObject.GetComponent<MovementController>().score);
        if (other.gameObject.GetComponent<MovementController>().score == other.gameObject.GetComponent<MovementController>().all){
            other.gameObject.GetComponent<MovementController>().wonText.text = "Gratulacje!";
        }
    }

    /* void OnCollisionEnter(Collision collision)
     {
         collision.gameObject.GetComponent<MovementController>().score += 1;
         gameObject.SetActive(false);
     }*/
}
