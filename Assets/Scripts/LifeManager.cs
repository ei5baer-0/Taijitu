using UnityEngine;
using UnityEngine.UI;

public class LifeManager : MonoBehaviour
{
    public Image lifeImage; // UI-Element, das die Lebensanzeige darstellt
    public Sprite[] lifeSprites; // Array von Sprites für die verschiedenen Lebenszustände

    public bool isDead { get; private set; }

    private int currentLifeIndex; // Aktueller Index im lifeSprites-Array
    private PlayerMovement playerMovement;
    public GameOverMenu gameOverMenu; 

    void Start()
    {
        // Initialisiert den aktuellen Lebensindex auf das letzte Sprite (vollständiges Leben)
        currentLifeIndex = lifeSprites.Length - 1;
        UpdateLifeImage(); // Aktualisiert die Lebensanzeige
        playerMovement = GetComponent<PlayerMovement>(); // Holt die PlayerMovement-Komponente
    }

    // Methode, um dem Spieler Schaden zuzufügen
    public void TakeDamage()
    {
        if (currentLifeIndex >= 1)
        {
            currentLifeIndex--; // Verringert den aktuellen Lebensindex
            UpdateLifeImage();

            // Spielt die Verletzungsanimation ab, wenn die PlayerMovement-Komponente vorhanden ist
            if (playerMovement != null)
            {
                playerMovement.PlayHurtAnimation();
            }
        }

        // Überprüft, ob der Lebensindex unter 1 liegt und der Spieler noch nicht tot ist
        if (currentLifeIndex < 1 && !isDead)
        {
            isDead = true; //Setzt den Todeszustand des Spielers auf true

            Debug.Log("Game Over for " + gameObject.name);

            playerMovement.PlayDeathAnimation();

            gameOverMenu.GameOver(); //Ruft die GameOver - Methode im GameOverMenu-Skript auf

        }
    }

    // Methode zur Aktualisierung der Lebensanzeige
    private void UpdateLifeImage()
    {
        lifeImage.sprite = lifeSprites[currentLifeIndex];
    }
}