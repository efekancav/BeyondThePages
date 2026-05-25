using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject pauseTitle;
    public GameObject pauseMainPanel;
    public GameObject pauseOptionsPanel;
    public GameObject pauseControlsPanel;

    [Header("Main Buttons")]
    public Button resumeButton;
    public Button optionsButton;
    public Button controlsButton;
    public Button mainMenuButton;
    public Button quitButton;

    [Header("Back Buttons")]
    public Button optionsBackButton;
    public Button controlsBackButton;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenu";

    private bool isPaused = false;

    private void Start()
    {
        SetupButtons();
        ForceResumeState();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    private void SetupButtons()
    {
        if (resumeButton != null)
            resumeButton.onClick.AddListener(ResumeGame);

        if (optionsButton != null)
            optionsButton.onClick.AddListener(ShowOptions);

        if (controlsButton != null)
            controlsButton.onClick.AddListener(ShowControls);

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(LoadMainMenu);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (optionsBackButton != null)
            optionsBackButton.onClick.AddListener(ShowPauseMain);

        if (controlsBackButton != null)
            controlsBackButton.onClick.AddListener(ShowPauseMain);
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        ShowPauseMain();
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        ShowPauseMain();
    }

    public void ShowPauseMain()
    {
        if (pauseTitle != null)
            pauseTitle.SetActive(true);

        if (pauseMainPanel != null)
            pauseMainPanel.SetActive(true);

        if (pauseOptionsPanel != null)
            pauseOptionsPanel.SetActive(false);

        if (pauseControlsPanel != null)
            pauseControlsPanel.SetActive(false);
    }

    public void ShowOptions()
    {
        if (pauseTitle != null)
            pauseTitle.SetActive(false);

        if (pauseMainPanel != null)
            pauseMainPanel.SetActive(false);

        if (pauseOptionsPanel != null)
            pauseOptionsPanel.SetActive(true);

        if (pauseControlsPanel != null)
            pauseControlsPanel.SetActive(false);
    }

    public void ShowControls()
    {
        if (pauseTitle != null)
            pauseTitle.SetActive(false);

        if (pauseMainPanel != null)
            pauseMainPanel.SetActive(false);

        if (pauseOptionsPanel != null)
            pauseOptionsPanel.SetActive(false);

        if (pauseControlsPanel != null)
            pauseControlsPanel.SetActive(true);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;

        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogError("PauseMenu: Main Menu Scene Name boş!");
            return;
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Debug.Log("Quit Game");
        Application.Quit();
    }

    private void ForceResumeState()
    {
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        ShowPauseMain();
    }

    public bool IsPaused()
    {
        return isPaused;
    }
}