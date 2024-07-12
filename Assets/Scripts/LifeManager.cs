using UnityEngine;
using UnityEngine.UI;

public class LifeManager : MonoBehaviour
{
    public Image lifeImage;
    public Sprite[] lifeSprites;
    private int currentLifeIndex;

    void Start()
    {
        currentLifeIndex = lifeSprites.Length - 1; // Startet mit dem letzten Sprite (vollständiges Leben)
        UpdateLifeImage();
    }

    public void TakeDamage()
    {
        if (currentLifeIndex >= 1)
        {
            currentLifeIndex--;
            UpdateLifeImage();
        }

        if (currentLifeIndex < 1)
        {
            Debug.Log("Game Over for " + gameObject.name);
        }
    }

    /*
    public void Heal()
    {
        if (currentLifeIndex == 3)
        {
            currentLifeIndex++;
            UpdateLifeImage();
        }
    }
    */

    private void UpdateLifeImage()
    {
    lifeImage.sprite = lifeSprites[currentLifeIndex];
    }
}
