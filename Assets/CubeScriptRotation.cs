using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateObject : MonoBehaviour
{
    public float speed = 50;
    private float alpha;

    void Update()
    {
   
        float angle = speed * Time.deltaTime;
        alpha = alpha + angle;
        transform.rotation = Quaternion.Euler(0, alpha, 0);
    }
}