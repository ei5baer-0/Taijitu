using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class GameOverMenu : MonoBehaviour
{
    public GameObject gameOverUI;
    public GameObject gameUI;
    public GameObject pauseMenuUI;
    public Button quitButton;
    public Button restartButton;

    public Sprite quitButtonNormal;
    public Sprite quitButtonHover;
    public Sprite restartButtonNormal;
    public Sprite restartButtonHover;

    public bool gameover = false;

    void Start()
    {
        gameOverUI.SetActive(false);
        quitButton.onClick.AddListener(QuitGame);
        restartButton.onClick.AddListener(RestartGame);

        AddEventTrigger(quitButton, quitButtonNormal, quitButtonHover);
        AddEventTrigger(restartButton, restartButtonNormal, restartButtonHover);
    }

    void Update()
    {
        if (gameover == true)
        {
            StartCoroutine(Timer());
            gameOverUI.SetActive(true);
            gameUI.SetActive(false);
            pauseMenuUI.SetActive(false);
            Time.timeScale = 0f;
            gameover = false;
        }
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

    private IEnumerator Timer()
    {
        yield return new WaitForSeconds(2f);

    }
}
