using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DeathMenu : MonoBehaviour
{
    [Header("Panel")]
    public GameObject deathPanel;

    [Header("Buttons")]
    public Button restartButton;
    public Button mainMenuButton;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenu";

    private void Awake()
    {
        Time.timeScale = 1f;

        if (deathPanel != null)
            deathPanel.SetActive(false);
    }

    private void Start()
    {
        SetupButtons();
        HideDeathPanel();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Time.timeScale = 1f;
        HideDeathPanel();
    }

    private void SetupButtons()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartLevel);
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(LoadMainMenu);
        }
    }

    public void ShowDeathPanel()
    {
        Time.timeScale = 0f;

        if (deathPanel != null)
            deathPanel.SetActive(true);
    }

    public void HideDeathPanel()
    {
        Time.timeScale = 1f;

        if (deathPanel != null)
            deathPanel.SetActive(false);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;

        if (deathPanel != null)
            deathPanel.SetActive(false);

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;

        if (deathPanel != null)
            deathPanel.SetActive(false);

        SceneManager.LoadScene(mainMenuSceneName);
    }
}