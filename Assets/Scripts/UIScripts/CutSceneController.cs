using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CutsceneController : MonoBehaviour
{
    [Header("Cutscene Images")]
    public Image cutsceneImage;
    public Sprite[] cutsceneSprites;

    [Header("Fade")]
    public Image fadePanel;
    public float fadeDuration = 0.5f;

    [Header("Timing")]
    public float imageDuration = 3f;

    [Header("Scene Settings")]
    public string nextSceneName = "10_dung";

    private bool isLoadingNextScene = false;

    private void Start()
    {
        Time.timeScale = 1f;
        StartCoroutine(PlayCutsceneRoutine());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape))
        {
            LoadNextScene();
        }
    }

    private IEnumerator PlayCutsceneRoutine()
    {
        if (cutsceneImage == null || cutsceneSprites == null || cutsceneSprites.Length == 0)
        {
            LoadNextScene();
            yield break;
        }

        if (fadePanel != null)
            SetFadeAlpha(1f);

        for (int i = 0; i < cutsceneSprites.Length; i++)
        {
            cutsceneImage.sprite = cutsceneSprites[i];
            cutsceneImage.enabled = true;

            yield return Fade(1f, 0f);

            yield return new WaitForSeconds(imageDuration);

            yield return Fade(0f, 1f);
        }

        LoadNextScene();
    }

    private IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        if (fadePanel == null)
            yield break;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float progress = timer / fadeDuration;

            float alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);
            SetFadeAlpha(alpha);

            yield return null;
        }

        SetFadeAlpha(targetAlpha);
    }

    private void SetFadeAlpha(float alpha)
    {
        if (fadePanel == null)
            return;

        Color color = fadePanel.color;
        color.a = alpha;
        fadePanel.color = color;
    }

    private void LoadNextScene()
    {
        if (isLoadingNextScene)
            return;

        isLoadingNextScene = true;
        Time.timeScale = 1f;

        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("CutsceneController: Next Scene Name boş!");
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }
}