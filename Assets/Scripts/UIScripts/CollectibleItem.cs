using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [Header("Collectible Settings")]
    public CollectibleType collectibleType;
    public int value = 1;

    [Header("Effects")]
    public GameObject collectEffect;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (CollectibleManager.instance == null)
        {
            Debug.LogWarning("CollectibleItem: CollectibleManager bulunamadı!");
            return;
        }

        if (CollectibleManager.instance.GetCollectibleType() != collectibleType)
        {
            Debug.LogWarning("CollectibleItem: Yanlış collectible type. Item: " + collectibleType + " Manager: " + CollectibleManager.instance.GetCollectibleType());
            return;
        }

        collected = true;

        CollectibleManager.instance.AddCollectible(value);

        if (collectEffect != null)
            Instantiate(collectEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}