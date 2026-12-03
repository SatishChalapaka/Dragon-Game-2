
using System;
using UnityEngine;

public class DragonUpgradeManager : MonoBehaviour
{
    public static DragonUpgradeManager Instance { get; private set; }

    [Header("Upgrade Increase Per Level")]
    [SerializeField] private float healthIncreasePerLevel = 5f;
    [SerializeField] private float fireRateIncreasePerLevel = 1f;
    [SerializeField] private float damageIncreasePerLevel = 5f;

    [Header("Upgrade Cost")]
    [SerializeField] private int baseUpgradeCost = 100;
    [SerializeField] private float costMultiplier = 1.5f;

    // Public read-only access to upgrade amounts
    public float HealthIncreasePerLevel => healthIncreasePerLevel;
    public float FireRateIncreasePerLevel => fireRateIncreasePerLevel;
    public float DamageIncreasePerLevel => damageIncreasePerLevel;

    public event Action<string, int> OnUpgradeChanged;

    private const string UpgradeKey = "DragonUpgrade_Level_";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public int GetUpgradeLevel(string dragonID)
    {
        if (string.IsNullOrEmpty(dragonID))
            return 0;

        return PlayerPrefs.GetInt(UpgradeKey + dragonID, 0);
    }

    public int GetNextUpgradeCost(string dragonID)
    {
        int level = GetUpgradeLevel(dragonID);

        float cost = baseUpgradeCost * Mathf.Pow(costMultiplier, level);

        return Mathf.CeilToInt(cost);
    }

    public float GetHealthBonus(string dragonID)
    {
        return GetUpgradeLevel(dragonID) * healthIncreasePerLevel;
    }

    public float GetFireRateBonus(string dragonID)
    {
        return GetUpgradeLevel(dragonID) * fireRateIncreasePerLevel;
    }

    public float GetDamageBonus(string dragonID)
    {
        return GetUpgradeLevel(dragonID) * damageIncreasePerLevel;
    }

    public bool TryPurchaseUpgrade(string dragonID)
    {
        if (string.IsNullOrEmpty(dragonID))
            return false;

        if (GoldManager.Instance == null)
        {
            Debug.LogError("GoldManager instance not found!");
            return false;
        }

        int price = GetNextUpgradeCost(dragonID);

        if (!GoldManager.Instance.SpendGold(price))
            return false;

        int newLevel = GetUpgradeLevel(dragonID) + 1;

        PlayerPrefs.SetInt(UpgradeKey + dragonID, newLevel);
        PlayerPrefs.Save();

        OnUpgradeChanged?.Invoke(dragonID, newLevel);

        Debug.Log($"Dragon {dragonID} upgraded to Level {newLevel}");

        return true;
    }
}
