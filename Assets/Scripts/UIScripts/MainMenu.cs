using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject optionsPanel;
    public GameObject controlsPanel;
    public GameObject gameTitle;

    [Header("Main Menu Buttons")]
    public Button playButton;
    public Button optionsButton;
    public Button controlsButton;
    public Button quitButton;

    [Header("Options Buttons")]
    public Button optionsBackButton;

    [Header("Controls Buttons")]
    public Button controlsBackButton;

    [Header("Scene Settings")]
    public string firstLevelSceneName = "1Room";

    private void Start()
    {
        SetupButtons();
        ShowMainMenu();
    }

    private void SetupButtons()
    {
        if (playButton != null)
            playButton.onClick.AddListener(PlayGame);

        if (optionsButton != null)
            optionsButton.onClick.AddListener(ShowOptions);

        if (controlsButton != null)
            controlsButton.onClick.AddListener(ShowControls);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (optionsBackButton != null)
            optionsBackButton.onClick.AddListener(ShowMainMenu);

        if (controlsBackButton != null)
            controlsBackButton.onClick.AddListener(ShowMainMenu);
    }

    public void PlayGame()
    {
        if (string.IsNullOrEmpty(firstLevelSceneName))
        {
            Debug.LogError("MainMenuController: First Level Scene Name boş!");
            return;
        }

        SceneManager.LoadScene(firstLevelSceneName);
    }

    public void ShowOptions()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        if (optionsPanel != null)
            optionsPanel.SetActive(true);

        if (gameTitle != null)
            gameTitle.SetActive(false);
    }

    public void ShowControls()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (controlsPanel != null)
            controlsPanel.SetActive(true);

        if (gameTitle != null)
            gameTitle.SetActive(false);
    }

    public void ShowMainMenu()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);

        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        if (controlsPanel != null)
            controlsPanel.SetActive(false);

        if (gameTitle != null)
            gameTitle.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}