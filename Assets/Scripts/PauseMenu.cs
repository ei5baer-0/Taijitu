using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public GameObject gameUI;
    public Button resumeButton;
    public Button quitButton;
    public Button restartButton;

    public Sprite resumeButtonNormal;
    public Sprite resumeButtonHover;
    public Sprite quitButtonNormal;
    public Sprite quitButtonHover;
    public Sprite restartButtonNormal;
    public Sprite restartButtonHover;

    private bool isPaused = false;

    void Start()
    {
        pauseMenuUI.SetActive(false);
        resumeButton.onClick.AddListener(Resume);
        quitButton.onClick.AddListener(QuitGame);
        restartButton.onClick.AddListener(RestartGame);

        AddEventTrigger(resumeButton, resumeButtonNormal, resumeButtonHover);
        AddEventTrigger(quitButton, quitButtonNormal, quitButtonHover);
        AddEventTrigger(restartButton, restartButtonNormal, restartButtonHover);
    }

    void Update()
    {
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

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        gameUI.SetActive(true);
        Time.timeScale = 1f;
        isPaused = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        gameUI.SetActive(false);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void AddEventTrigger(Button button, Sprite normalSprite, Sprite hoverSprite)
    {
        EventTrigger trigger = button.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry entryEnter = new EventTrigger.Entry();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((eventData) => { OnHoverEnter(button, hoverSprite); });
        trigger.triggers.Add(entryEnter);

        EventTrigger.Entry entryExit = new EventTrigger.Entry();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((eventData) => { OnHoverExit(button, normalSprite); });
        trigger.triggers.Add(entryExit);
    }

    private void OnHoverEnter(Button button, Sprite hoverSprite)
    {
        button.GetComponent<Image>().sprite = hoverSprite;
    }

    private void OnHoverExit(Button button, Sprite normalSprite)
    {
        button.GetComponent<Image>().sprite = normalSprite;
    }
}
