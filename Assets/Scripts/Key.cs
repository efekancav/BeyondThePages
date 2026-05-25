using UnityEngine;

public class Key : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected)
            return;

        if (!collision.CompareTag("Player"))
            return;

        collected = true;

        if (SFXManager.Instance != null && SFXManager.Instance.collect != null)
        {
            SFXManager.Instance.PlaySFX(SFXManager.Instance.collect);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.keysCollected++;
            Debug.Log("Keys collected! Total: " + GameManager.Instance.keysCollected);
        }

        if (CollectibleManager.instance != null)
        {
            CollectibleManager.instance.AddCollectible(1);
        }
        else
        {
            Debug.LogError("CollectibleManager.instance NULL. Bu sahnede çalışan CollectibleManager yok veya script compile olmadı.");
        }

        Destroy(gameObject);
    }
}