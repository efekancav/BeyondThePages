using UnityEngine;

public class Dung_LadderButton : MonoBehaviour
{
    public Sprite unpressedSprite;
    public Sprite pressedSprite;

    public Dung_ExtendingLadder targetLadder;

    private int objectsOnButton = 0;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPressingObject(other))
            return;

        objectsOnButton++;

        if (SFXManager.Instance != null && SFXManager.Instance.buttonPress != null)
            SFXManager.Instance.PlaySFX(SFXManager.Instance.buttonPress);

        if (spriteRenderer != null && pressedSprite != null)
            spriteRenderer.sprite = pressedSprite;

        if (targetLadder != null)
            targetLadder.RollOut();
        else
            Debug.LogWarning("Dung_LadderButton: Target Ladder bağlı değil!");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!IsPressingObject(other))
            return;

        objectsOnButton--;

        if (objectsOnButton <= 0)
        {
            objectsOnButton = 0;

            if (SFXManager.Instance != null && SFXManager.Instance.buttonRelease != null)
                SFXManager.Instance.PlaySFX(SFXManager.Instance.buttonRelease);

            if (spriteRenderer != null && unpressedSprite != null)
                spriteRenderer.sprite = unpressedSprite;

            if (targetLadder != null)
                targetLadder.RollBack();
        }
    }

    private bool IsPressingObject(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("MovableBox"))
            return true;

        Transform parent = other.transform.parent;

        while (parent != null)
        {
            if (parent.CompareTag("Player") || parent.CompareTag("MovableBox"))
                return true;

            parent = parent.parent;
        }

        return false;
    }
}