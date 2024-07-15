using UnityEngine;
using UnityEngine.UI;

public class LifeManager : MonoBehaviour
{
    public Image lifeImage;
    public Sprite[] lifeSprites;

    public bool isDead {  get; private set; }

    private int currentLifeIndex;
    private PlayerMovement playerMovement;

    void Start()
    {
        currentLifeIndex = lifeSprites.Length - 1; // Startet mit dem letzten Sprite (vollständiges Leben)
        UpdateLifeImage();
        playerMovement = GetComponent<PlayerMovement>();
    }

    public void TakeDamage()
    {
        if (currentLifeIndex >= 1)
        {
            currentLifeIndex--;
            UpdateLifeImage();

            if (playerMovement != null)
            {
                playerMovement.PlayHurtAnimation();
            }
        }

        if (currentLifeIndex < 1 && !isDead)
        {
            isDead = true;

            Debug.Log("Game Over for " + gameObject.name);

            playerMovement.PlayDeathAnimation();

            Application.Quit();
/*
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
*/
        }
    }

    private void UpdateLifeImage()
    {
        lifeImage.sprite = lifeSprites[currentLifeIndex];
    }
}