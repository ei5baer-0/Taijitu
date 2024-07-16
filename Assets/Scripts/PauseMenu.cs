using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI; // UI für das Pause-Menü
    public GameObject gameUI; // UI für das Spiel
    public Button resumeButton; // Button zum Fortsetzen des Spiels
    public Button quitButton; // Button zum Beenden des Spiels
    public Button restartButton; // Button zum Neustarten des Spiels

    public Sprite resumeButtonNormal; // Normales Sprite für den Fortsetzen-Button
    public Sprite resumeButtonHover; // Hover-Sprite für den Fortsetzen-Button
    public Sprite quitButtonNormal; // Normales Sprite für den Beenden-Button
    public Sprite quitButtonHover; // Hover-Sprite für den Beenden-Button
    public Sprite restartButtonNormal; // Normales Sprite für den Neustarten-Button
    public Sprite restartButtonHover; // Hover-Sprite für den Neustarten-Button

    private bool isPaused = false;

    void Start()
    {
        pauseMenuUI.SetActive(false); // Deaktiviert das Pause-Menü zu Beginn

        // Fügt den Button-Click-Event-Listenern die entsprechenden Methoden hinzu
        resumeButton.onClick.AddListener(Resume);
        quitButton.onClick.AddListener(QuitGame);
        restartButton.onClick.AddListener(RestartGame);

        // Fügt den EventTriggern für Hover-Effekte die entsprechenden Methoden hinzu
        AddEventTrigger(resumeButton, resumeButtonNormal, resumeButtonHover);
        AddEventTrigger(quitButton, quitButtonNormal, quitButtonHover);
        AddEventTrigger(restartButton, restartButtonNormal, restartButtonHover);
    }

    void Update()
    {
        // Überprüft, ob die Escape-Taste gedrückt wurde, um das Spiel zu pausieren oder fortzusetzen
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    // Methode die das Spiel weiterführt
    public void Resume()
    {
        pauseMenuUI.SetActive(false); // Deaktiviert das Pause-Menü
        gameUI.SetActive(true); // Aktiviert das Spiel-UI
        Time.timeScale = 1f; // Setzt die Spielzeit wieder auf normal (nicht pausiert)
        isPaused = false; // Setzt den Pausenstatus auf false
    }

    // Methode die das Spiel pausiert
    void Pause()
    {
        pauseMenuUI.SetActive(true); // Aktiviert das Pause-Menü
        gameUI.SetActive(false); // Deaktiviert das Spiel-UI
        Time.timeScale = 0f; // Pausiert das Spiel
        isPaused = true; // Setzt den Pausenstatus auf true
    }

    // Methode die das Spiel beendet
    public void QuitGame()
    {
        Application.Quit();
    }

    // Methode die das Spiel neustartet
    public void RestartGame()
    {
        Time.timeScale = 1f; // Setzt die Spielzeit wieder auf normal (nicht pausiert)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Lädt die aktuelle Szene neu
    }

    private void AddEventTrigger(Button button, Sprite normalSprite, Sprite hoverSprite)
    {
        // Fügt einen EventTrigger zu einem Button hinzu, um Hover-Effekte zu unterstützen
        EventTrigger trigger = button.gameObject.AddComponent<EventTrigger>();

        // Event beim Betreten des Buttons (Hover)
        EventTrigger.Entry entryEnter = new EventTrigger.Entry();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((eventData) => { OnHoverEnter(button, hoverSprite); });
        trigger.triggers.Add(entryEnter);

        // Event beim Verlassen des Buttons (Ende von Hover)
        EventTrigger.Entry entryExit = new EventTrigger.Entry();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((eventData) => { OnHoverExit(button, normalSprite); });
        trigger.triggers.Add(entryExit);
    }

    private void OnHoverEnter(Button button, Sprite hoverSprite)
    {
        // Setzt das Hover-Sprite, wenn der Mauszeiger über den Button bewegt wird
        button.GetComponent<Image>().sprite = hoverSprite;
    }

    private void OnHoverExit(Button button, Sprite normalSprite)
    {
        // Setzt das normale Sprite, wenn der Mauszeiger den Button verlässt
        button.GetComponent<Image>().sprite = normalSprite;
    }
}
