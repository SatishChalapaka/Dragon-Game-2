
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DragonUnlockPrice
{
    public DragonData dragon;

    [Min(0)]
    public int goldCost = 500;
}

public class DragonCollectionUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform content;
    [SerializeField] private DragonCardUI dragonCardPrefab;
    [SerializeField] private DragonCollectionManager collectionManager;
    [SerializeField] private GoldManager goldManager;
    [SerializeField] private DragonPreviewController previewController;

    [Header("Dragon Prices")]
    [SerializeField] private int defaultGoldCost = 500;

    [SerializeField]
    private List<DragonUnlockPrice> dragonPrices =
        new List<DragonUnlockPrice>();

    private readonly List<DragonCardUI> spawnedCards =
        new List<DragonCardUI>();

    private bool isInitialized;

    private void Start()
    {
        Initialize();
    }

    private void Initialize()
    {
        if (isInitialized)
            return;

        if (collectionManager == null)
            collectionManager = DragonCollectionManager.Instance;

        if (goldManager == null)
            goldManager = GoldManager.Instance;

        if (collectionManager == null)
        {
            Debug.LogError("DragonCollectionUI: DragonCollectionManager missing!", this);
            return;
        }

        if (goldManager == null)
        {
            Debug.LogError("DragonCollectionUI: GoldManager missing!", this);
            return;
        }

        if (content == null || dragonCardPrefab == null)
        {
            Debug.LogError("DragonCollectionUI: UI references missing!", this);
            return;
        }

        collectionManager.OnDragonSelected += HandleDragonSelected;
        goldManager.OnGoldChanged += HandleGoldChanged;

        isInitialized = true;

        GenerateCards();
    }

    private void GenerateCards()
    {
        ClearCards();

        foreach (DragonData dragon in collectionManager.Dragons)
        {
            if (dragon == null)
                continue;

            DragonCardUI card = Instantiate(dragonCardPrefab, content);
            spawnedCards.Add(card);
        }

        RefreshCards();
    }

    private void RefreshCards()
    {
        if (collectionManager == null || goldManager == null)
            return;

        for (int i = 0; i < spawnedCards.Count; i++)
        {
            DragonCardUI card = spawnedCards[i];

            if (card == null || i >= collectionManager.Dragons.Count)
                continue;

            DragonData dragon = collectionManager.Dragons[i];

            if (dragon == null)
                continue;

            bool unlocked = collectionManager.IsUnlocked(dragon);
            bool selected = collectionManager.SelectedDragon == dragon;

            card.Setup(
                dragon,
                unlocked,
                selected,
                GetGoldPrice(dragon),
                HandleCardSelected,
                HandlePurchase
            );
        }
    }

    private int GetGoldPrice(DragonData dragon)
    {
        foreach (DragonUnlockPrice price in dragonPrices)
        {
            if (price != null && price.dragon == dragon)
                return Mathf.Max(0, price.goldCost);
        }

        return Mathf.Max(0, defaultGoldCost);
    }

    private void HandleCardSelected(DragonData dragon)
    {
        if (dragon == null)
            return;

        // Always display the clicked dragon's preview.
        if (previewController != null)
            previewController.ShowPreview(dragon);

        // Locked dragons can be previewed, but not equipped.
        if (!collectionManager.IsUnlocked(dragon))
        {
            Debug.Log(dragon.dragonName + " is locked. Purchase it first.");
            return;
        }

        // Equip only an unlocked dragon.
        collectionManager.SelectDragon(dragon.dragonID);

        RefreshCards();
    }

    private void HandlePurchase(DragonData dragon)
    {
        if (dragon == null)
            return;

        if (collectionManager.IsUnlocked(dragon))
        {
            Debug.Log("Dragon is already unlocked.");
            return;
        }

        int price = GetGoldPrice(dragon);

        if (price <= 0)
        {
            Debug.LogWarning("Invalid dragon purchase price: " + price);
            return;
        }

        if (goldManager.TotalGold < price)
        {
            Debug.LogWarning(
                "Not enough Gold! Required: " + price +
                ", Available: " + goldManager.TotalGold
            );
            return;
        }

        if (!goldManager.SpendGold(price))
        {
            Debug.LogWarning("Dragon purchase failed. Gold was not deducted.");
            return;
        }

        bool unlocked = collectionManager.UnlockDragon(dragon.dragonID);

        if (!unlocked)
        {
            goldManager.AddGold(price);
            Debug.LogError("Dragon unlock failed. Gold has been refunded.");
            return;
        }

        // Automatically equip the newly purchased dragon.
        collectionManager.SelectDragon(dragon.dragonID);

        // Refresh all cards: new dragon EQUIPPED, previous dragon EQUIP.
        RefreshCards();

        Debug.Log(
            dragon.dragonName +
            " purchased and equipped successfully for " +
            price + " Gold!"
        );
    }

    private void HandleDragonSelected(DragonData dragon)
    {
        RefreshCards();
    }

    private void HandleGoldChanged(int newGoldAmount)
    {
        RefreshCards();
    }

    private void ClearCards()
    {
        foreach (DragonCardUI card in spawnedCards)
        {
            if (card != null)
                Destroy(card.gameObject);
        }

        spawnedCards.Clear();
    }

    private void OnDestroy()
    {
        if (collectionManager != null)
            collectionManager.OnDragonSelected -= HandleDragonSelected;

        if (goldManager != null)
            goldManager.OnGoldChanged -= HandleGoldChanged;
    }
}
