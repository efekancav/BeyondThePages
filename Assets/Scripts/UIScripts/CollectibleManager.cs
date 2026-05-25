using UnityEngine;
using UnityEngine.SceneManagement;

public class CollectibleManager : MonoBehaviour
{
    public static CollectibleManager instance;

    public enum CollectMode
    {
        LevelBased,
        ChapterBased
    }

    [Header("Collectible Settings")]
    public CollectibleType collectibleType;
    public CollectMode collectMode;

    [Header("Requirement")]
    public int requiredAmount = 1;
    public int currentAmount = 0;

    private static int savedDiamondCount = 0;
    private static int savedFlowerCount = 0;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        ApplySceneSettings();
        InitializeCollectibleCount();
        UpdateUI();

        Debug.Log("CollectibleManager READY: " + SceneManager.GetActiveScene().name + " -> " + currentAmount + "/" + requiredAmount);
    }

    private void ApplySceneSettings()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "10_dung")
        {
            collectibleType = CollectibleType.Key;
            collectMode = CollectMode.LevelBased;
            requiredAmount = 1;
        }
        else if (sceneName == "11_dung")
        {
            collectibleType = CollectibleType.Key;
            collectMode = CollectMode.LevelBased;
            requiredAmount = 2;
        }
        else if (sceneName == "12_dung")
        {
            collectibleType = CollectibleType.Key;
            collectMode = CollectMode.LevelBased;
            requiredAmount = 9;
        }
        else if (sceneName == "13_dung")
        {
            collectibleType = CollectibleType.Key;
            collectMode = CollectMode.LevelBased;
            requiredAmount = 16;
        }
        else if (
            sceneName == "1Room" ||
            sceneName == "2.3Room" ||
            sceneName == "4Room" ||
            sceneName == "5.6.7Room" ||
            sceneName == "8Room" ||
            sceneName == "9Room"
        )
        {
            collectibleType = CollectibleType.Diamond;
            collectMode = CollectMode.ChapterBased;
            requiredAmount = 4;
        }
        else if (
            sceneName == "Grass1Room" ||
            sceneName == "Grass2.3.4.5Room" ||
            sceneName == "Grass6.7Room" ||
            sceneName == "Grass8Room"
        )
        {
            collectibleType = CollectibleType.Flower;
            collectMode = CollectMode.ChapterBased;
            requiredAmount = 7;
        }
    }

    private void InitializeCollectibleCount()
    {
        if (collectMode == CollectMode.LevelBased)
        {
            currentAmount = 0;
            return;
        }

        if (collectMode == CollectMode.ChapterBased)
        {
            if (collectibleType == CollectibleType.Diamond)
            {
                currentAmount = savedDiamondCount;
            }
            else if (collectibleType == CollectibleType.Flower)
            {
                currentAmount = savedFlowerCount;
            }
        }
    }

    public void AddCollectible(int amount)
    {
        currentAmount += amount;

        if (currentAmount > requiredAmount)
            currentAmount = requiredAmount;

        if (collectMode == CollectMode.ChapterBased)
        {
            if (collectibleType == CollectibleType.Diamond)
            {
                savedDiamondCount = currentAmount;
            }
            else if (collectibleType == CollectibleType.Flower)
            {
                savedFlowerCount = currentAmount;
            }
        }

        UpdateUI();

        Debug.Log("Collectible added: " + currentAmount + "/" + requiredAmount);
    }

    public bool HasEnoughCollectibles()
    {
        return currentAmount >= requiredAmount;
    }

    public int GetCurrentAmount()
    {
        return currentAmount;
    }

    public int GetRequiredAmount()
    {
        return requiredAmount;
    }

    public CollectibleType GetCollectibleType()
    {
        return collectibleType;
    }

    public void ResetSavedChapterCollectibles()
    {
        if (collectibleType == CollectibleType.Diamond)
        {
            savedDiamondCount = 0;
        }
        else if (collectibleType == CollectibleType.Flower)
        {
            savedFlowerCount = 0;
        }

        currentAmount = 0;
        UpdateUI();
    }

    private void UpdateUI()
    {
        CollectibleUI collectibleUI = FindObjectOfType<CollectibleUI>();

        if (collectibleUI != null)
        {
            collectibleUI.UpdateCollectibleUI();
        }
    }
}