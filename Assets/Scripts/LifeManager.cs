using UnityEngine;
using UnityEngine.UI;

public class LifeManager : MonoBehaviour
{
    public Image lifeImage;
    public Sprite[] lifeSprites; // Ein Array, das deine Lebens-Sprites enthält
    private int currentLifeIndex;

    void Start()
    {
        currentLifeIndex = lifeSprites.Length - 1; // Startet mit dem letzten Sprite (vollständiges Leben)
        UpdateLifeImage();
    }

    public void TakeDamage()
    {
        if (currentLifeIndex > 0)
        {
            currentLifeIndex--;
            UpdateLifeImage();
        }
        else
        {
            // Handle game over logic here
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
