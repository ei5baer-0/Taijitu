using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class GameOverMenu : MonoBehaviour
{
    public GameObject gameOverUI; // UI-Element, das den Game Over Screen zeigt
    public GameObject gameUI; // UI-Element für das Spiel-Interface
    public GameObject pauseMenuUI; // UI-Element für das Pause-Menu
    public Button quitButton; // Button zum Beenden des Spiels
    public Button restartButton; // Button zum Neustarten des Spiels

    public Sprite quitButtonNormal; // Sprite für den normalen Zustand des Quit-Buttons
    public Sprite quitButtonHover; // Sprite für den Hover-Zustand des Quit-Buttons
    public Sprite restartButtonNormal; // Sprite für den normalen Zustand des Restart-Buttons
    public Sprite restartButtonHover; // Sprite für den Hover-Zustand des Restart-Buttons

    public bool gameover = false; // Boolean, der angibt, ob ein Spieler gestorben ist
    private int timer = 2; // Timer für Zeit nach einem Tod eines Spielers

    void Start()
    {
        // Deaktiviert das GameOver-UI zu Beginn
        gameOverUI.SetActive(false);

        // Fügt Event-Listener für die Buttons hinzu
        quitButton.onClick.AddListener(QuitGame);
        restartButton.onClick.AddListener(RestartGame);

        // Fügt Event-Trigger für Hover-Effekte der Buttons hinzu
        AddEventTrigger(quitButton, quitButtonNormal, quitButtonHover);
        AddEventTrigger(restartButton, restartButtonNormal, restartButtonHover);
    }

    // Methode, um das Spiel zu beenden
    public void QuitGame()
    {
        Application.Quit();
    }

    // Methode, um das Spiel neu zu starten
    public void RestartGame()
    {
        Time.timeScale = 1f; // Setzt die Spielzeit zurück auf normale Geschwindigkeit
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Lädt die aktuelle Szene neu
    }

    // Methode, die aufgerufen wird, wenn ein Spieler stirbt
    public void GameOver()
    {
            StartCoroutine(SpielBeendenTimer());
    }

    // Methode zum Hinzufügen von Event-Triggern für Hover-Effekte an Buttons
    private void AddEventTrigger(Button button, Sprite normalSprite, Sprite hoverSprite)
    {
        EventTrigger trigger = button.gameObject.AddComponent<EventTrigger>();

        // Event-Trigger für das Betreten des Hover-Zustands
        EventTrigger.Entry entryEnter = new EventTrigger.Entry();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((eventData) => { OnHoverEnter(button, hoverSprite); });
        trigger.triggers.Add(entryEnter);

        // Event-Trigger für das Verlassen des Hover-Zustands
        EventTrigger.Entry entryExit = new EventTrigger.Entry();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((eventData) => { OnHoverExit(button, normalSprite); });
        trigger.triggers.Add(entryExit);
    }

    // Methode, die aufgerufen wird, wenn der Mauszeiger über den Button fährt
    private void OnHoverEnter(Button button, Sprite hoverSprite)
    {
        button.GetComponent<Image>().sprite = hoverSprite;
    }

    // Methode, die aufgerufen wird, wenn der Mauszeiger den Button verlässt
    private void OnHoverExit(Button button, Sprite normalSprite)
    {
        button.GetComponent<Image>().sprite = normalSprite;
    }

    // Coroutine, die das Spielende nach einem Spielertod verwaltet
    IEnumerator SpielBeendenTimer()
    {
        yield return new WaitForSeconds(timer);
        gameOverUI.SetActive(true);
        gameUI.SetActive(false);
        pauseMenuUI.SetActive(false);
        Time.timeScale = 0f;
    }
}
