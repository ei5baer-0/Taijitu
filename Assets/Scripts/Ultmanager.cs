using UnityEngine;
using UnityEngine.UI;

public class UltManager : MonoBehaviour
{
    public Image ultImage; // Referenz für das Ult-Sprite
    public Sprite[] ultSprites; // Ein Array, das Ult-Sprites enthält
    public int currentUltIndex; // Aktueller Index des Ult-Sprites im Array


    void Start()
    {
        currentUltIndex = ultSprites.Length - 1; // Startet mit dem höchsten Ulti-Index
        UpdateUltImage(); // Aktualisiert das Ult-Sprite im UI
    }

    // Verringert den Ult-Index und aktualisiert das Ult-Sprite im UI, erhöht aber die Ult Ladung
    public void IncreaseUlt()
    {
        if (currentUltIndex > 0)
        {
            currentUltIndex--;
            UpdateUltImage();
        }
    }

    // Aktualisiert das Ult-Sprite im UI basierend auf dem aktuellen Ult-Index
    public void UpdateUltImage()
    {
        ultImage.sprite = ultSprites[currentUltIndex];
    }
}

