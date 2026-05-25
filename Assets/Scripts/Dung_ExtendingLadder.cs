using UnityEngine;
using System.Collections;

public class Dung_ExtendingLadder : MonoBehaviour
{
    [Header("Ladder Setup")]
    public GameObject[] ladderPieces;
    public float dropSpeed = 0.15f;

    [Header("Ladder Trigger")]
    public Collider2D ladderTriggerCollider;

    [Header("Settings")]
    public bool keepFirstPieceVisible = true;

    private Coroutine currentCoroutine;
    private Vector3[] originalPositions;

    void Awake()
    {
        if (ladderTriggerCollider == null)
            ladderTriggerCollider = GetComponent<Collider2D>();
    }

    void Start()
    {
        originalPositions = new Vector3[ladderPieces.Length];

        for (int i = 0; i < ladderPieces.Length; i++)
        {
            if (ladderPieces[i] == null)
                continue;

            originalPositions[i] = ladderPieces[i].transform.localPosition;

            if (keepFirstPieceVisible && i == 0)
                ladderPieces[i].SetActive(true);
            else
                ladderPieces[i].SetActive(false);
        }

        if (ladderTriggerCollider != null)
            ladderTriggerCollider.enabled = false;
    }

    public void RollOut()
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(RevealPiecesSmoothly());
    }

    public void RollBack()
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(HidePiecesSmoothly());
    }

    private IEnumerator RevealPiecesSmoothly()
    {
        if (ladderTriggerCollider != null)
            ladderTriggerCollider.enabled = false;

        int startIndex = keepFirstPieceVisible ? 1 : 0;

        for (int i = startIndex; i < ladderPieces.Length; i++)
        {
            GameObject piece = ladderPieces[i];

            if (piece == null)
                continue;

            SpriteRenderer spriteRenderer = piece.GetComponent<SpriteRenderer>();

            if (spriteRenderer == null)
            {
                piece.SetActive(true);
                continue;
            }

            Vector3 finalPosition = originalPositions[i];
            float pieceHeight = spriteRenderer.bounds.size.y;

            Vector3 hiddenPosition = finalPosition + new Vector3(0f, pieceHeight, 0f);

            piece.transform.localPosition = hiddenPosition;
            piece.SetActive(true);

            float timer = 0f;

            while (timer < dropSpeed)
            {
                timer += Time.deltaTime;
                float progress = timer / dropSpeed;

                piece.transform.localPosition = Vector3.Lerp(hiddenPosition, finalPosition, progress);

                yield return null;
            }

            piece.transform.localPosition = finalPosition;
        }

        if (ladderTriggerCollider != null)
            ladderTriggerCollider.enabled = true;
    }

    private IEnumerator HidePiecesSmoothly()
    {
        if (ladderTriggerCollider != null)
            ladderTriggerCollider.enabled = false;

        int endIndex = keepFirstPieceVisible ? 1 : 0;

        for (int i = ladderPieces.Length - 1; i >= endIndex; i--)
        {
            GameObject piece = ladderPieces[i];

            if (piece == null)
                continue;

            SpriteRenderer spriteRenderer = piece.GetComponent<SpriteRenderer>();

            if (spriteRenderer == null)
            {
                piece.SetActive(false);
                continue;
            }

            Vector3 startPosition = originalPositions[i];
            float pieceHeight = spriteRenderer.bounds.size.y;

            Vector3 hiddenPosition = startPosition + new Vector3(0f, pieceHeight, 0f);

            float timer = 0f;

            while (timer < dropSpeed)
            {
                timer += Time.deltaTime;
                float progress = timer / dropSpeed;

                piece.transform.localPosition = Vector3.Lerp(startPosition, hiddenPosition, progress);

                yield return null;
            }

            piece.transform.localPosition = startPosition;
            piece.SetActive(false);
        }

        if (keepFirstPieceVisible && ladderPieces.Length > 0 && ladderPieces[0] != null)
        {
            ladderPieces[0].transform.localPosition = originalPositions[0];
            ladderPieces[0].SetActive(true);
        }
    }
}