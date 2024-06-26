using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    public float parallaxEffect; // Die Parallax-Effekt-Intensität
    private float length, startpos;
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
        startpos = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        float temp = (cam.position.x * (1 - parallaxEffect));
        float dist = (cam.position.x * parallaxEffect);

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