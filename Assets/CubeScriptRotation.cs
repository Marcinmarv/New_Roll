using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateObject : MonoBehaviour
{
    // Okreœlenie prêdkoœci obrotu obiektu
    public float speed = 50;

    // Aktualny k¹t obrotu obiektu
    private float alpha;

    void Update()
    {
        // Okreœlenie o ile ma siê obróciæ obiekt z uwzglêdnieniem czasu jaki up³yn¹³ od wyrysowania ostatniej klatki
        float angle = speed * Time.deltaTime;

        // Zwiêkszenie k¹ta obrotu obiektu
        alpha = alpha + angle;

        // Utworzenie kwaterniona na podstawie aktualnego k¹ta obrotu i przypisanie go do pola rotation w celu nadania w³aœciwej orientacji obiektu
        transform.rotation = Quaternion.Euler(0, alpha, 0);
    }
}