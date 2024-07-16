using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public float parallaxEffect; // Die Parallax-Effekt-Intensität
    private float length, startpos; // Länge des Hintergrund-Sprites und Startposition des Hintergrunds
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform; // Holt die Transform-Komponente der Hauptkamera
        startpos = transform.position.x; // Setzt die Startposition des Hintergrunds
        length = GetComponent<SpriteRenderer>().bounds.size.x; // Bestimmt die Länge des Sprite-Renderers
    }

    void Update()
    {
        float temp = (cam.position.x * (1 - parallaxEffect)); // Berechnet die temporäre Position des Hintergrunds
        float dist = (cam.position.x * parallaxEffect); // Berechnet die Parallax-Distanz

        // Setze die neue Position des Hintergrunds
        transform.position = new Vector3(startpos + dist, transform.position.y, transform.position.z);

        // Prüfe, ob der Hintergrund außerhalb der Kamerasicht ist und setze ihn entsprechend neu
        if (temp > startpos + length)
        {
            startpos += 2 * length;
        }
        else if (temp < startpos - length)
        {
            startpos -= 2 * length;
        }
    }
}