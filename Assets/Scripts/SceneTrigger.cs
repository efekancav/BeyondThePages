using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTrigger : MonoBehaviour
{
    public string sceneToLoad;
    public float delayInSeconds = 0.5f;

    private bool isLoading = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null && !other.CompareTag("Player"))
            return;

        if (isLoading)
            return;

        isLoading = true;

        if (SceneManager.GetActiveScene().name == "1Room")
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.lastRoom1Position = other.transform.position + new Vector3(0f, -2f, 0f);
                GameManager.Instance.hasStoredPosition = true;
            }
        }

        StartCoroutine(LoadSceneWithDelay());
    }

    IEnumerator LoadSceneWithDelay()
    {
        if (SFXManager.Instance != null && SFXManager.Instance.levelFinish != null)
        {
            SFXManager.Instance.PlaySFX(SFXManager.Instance.levelFinish);
        }

        yield return new WaitForSeconds(delayInSeconds);

        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogError("SceneTrigger: sceneToLoad boş bırakılmış!");
            isLoading = false;
        }
    }
}