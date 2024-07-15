using UnityEngine;
using UnityEngine.UI;

public class UltManager : MonoBehaviour
{
    public Image ultImage;
    public Sprite[] ultSprites; // Ein Array, das deine Ulti-Sprites enthält
    public int currentUltIndex;

    void Start()
    {
        currentUltIndex = ultSprites.Length - 1; // Startet mit dem höchsten Ulti-Index
        UpdateUltImage();
    }

    public void IncreaseUlt()
    {
        if (currentUltIndex > 0)
        {
            currentUltIndex--;
            UpdateUltImage();
        }
    }

    public void UpdateUltImage()
    {
        ultImage.sprite = ultSprites[currentUltIndex];
    }
}
