using UnityEngine;
using UnityEngine.UI;

public class UltManager : MonoBehaviour
{
    public Image ultImage;
    public Sprite[] ultSprites;
    private int currentUltIndex;

    void Start()
    {
        currentUltIndex = ultSprites.Length - 1; // Startet mit dem letzten Sprite (Ultimate auf 0)
        UpdateUltImage();
    }

    public void UltEnemyHit()
    {
        if (currentUltIndex >= 1)
        {
            currentUltIndex--;
            UpdateUltImage();
        }
    }

    private void UpdateUltImage()
    {
    ultImage.sprite = ultSprites[currentUltIndex];
    }
}
