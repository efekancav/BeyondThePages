using UnityEngine;

public class SlowFallZone : MonoBehaviour
{
    [Header("Slow Fall Settings")]
    public float zoneGravity = 0.3f;
    public float maxFallSpeed = -2f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController playerController = other.GetComponentInParent<PlayerController>();

        if (playerController == null)
            return;

        playerController.EnterDropZone(zoneGravity, maxFallSpeed);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerController playerController = other.GetComponentInParent<PlayerController>();

        if (playerController == null)
            return;

        playerController.ExitDropZone();
    }
}