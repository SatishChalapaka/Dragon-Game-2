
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

    [Header("Dragon Prices")]
    [SerializeField] private int defaultGoldCost = 500;
    [SerializeField] private List<DragonUnlockPrice> dragonPrices =
        new List<DragonUnlockPrice>();

    private readonly List<DragonCardUI> spawnedCards =
        new List<DragonCardUI>();

    private void Start()
    {
        if (collectionManager == null)
            collectionManager = DragonCollectionManager.Instance;

        if (goldManager == null)
            goldManager = GoldManager.Instance;

        if (collectionManager == null)
        {
            Debug.LogError("DragonCollectionManager missing!", this);
            return;
        }

        if (goldManager == null)
        {
            Debug.LogError("GoldManager missing!", this);
            return;
        }

        if (content == null || dragonCardPrefab == null)
        {
            Debug.LogError("DragonCollectionUI references missing!", this);
            return;
        }

        collectionManager.OnDragonSelected += HandleDragonSelected;
        goldManager.OnGoldChanged += HandleGoldChanged;

        GenerateCards();
    }

    private void GenerateCards()
    {
        ClearCards();

        foreach (DragonData dragon in collectionManager.Dragons)
        {
            if (dragon == null)
                continue;

            DragonCardUI card = Instantiate(
                dragonCardPrefab,
                content
            );

            spawnedCards.Add(card);
        }

        RefreshCards();
    }

    private void RefreshCards()
    {
        if (collectionManager == null || goldManager == null)
            return;

        foreach (DragonCardUI card in spawnedCards)
        {
            if (card == null || card.Data == null)
                continue;

            DragonData dragon = card.Data;

            // Data is assigned during the first setup.
            // Cards are rebuilt below when necessary.
        }

        for (int i = 0; i < spawnedCards.Count; i++)
        {
            DragonCardUI card = spawnedCards[i];

            if (card == null)
                continue;

            DragonData dragon = collectionManager.Dragons[i];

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

        if (collectionManager.SelectDragon(dragon.dragonID))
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

        if (goldManager.TotalGold < price)
        {
            Debug.LogWarning(
                "Not enough gold! Required: " + price +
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
            // Refund if unlocking unexpectedly fails.
            goldManager.AddGold(price);

            Debug.LogError(
                "Dragon unlock failed. Gold has been refunded."
            );

            return;
        }

        Debug.Log(
            dragon.dragonName + " unlocked for " +
            price + " gold!"
        );

        RefreshCards();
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
