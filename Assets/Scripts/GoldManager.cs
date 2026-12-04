
using System;
using UnityEngine;

public class GoldManager : MonoBehaviour
{
    public static GoldManager Instance { get; private set; }

    [Header("Gold Settings")]
    [SerializeField] private int startingGold = 0;

    [Header("Gem Settings")]
    [SerializeField] private int startingGems = 0;

    private const string GOLD_KEY = "DragonFury_TotalGold";
    private const string GEMS_KEY = "DragonFury_TotalGems";

    public int TotalGold { get; private set; }
    public int TotalGems { get; private set; }

    public event Action<int> OnGoldChanged;
    public event Action<int> OnGemsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadCurrencies();
    }

    private void LoadCurrencies()
    {
        TotalGold = PlayerPrefs.GetInt(
            GOLD_KEY,
            startingGold
        );

        TotalGems = PlayerPrefs.GetInt(
            GEMS_KEY,
            startingGems
        );

        Debug.Log(
            "Currencies Loaded | Gold: " +
            TotalGold + " | Gems: " + TotalGems
        );
    }

    private void Update()
    {
        // Testing shortcuts.
        if (Input.GetKeyDown(KeyCode.G))
        {
            AddGold(1000);
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            SpendGold(500);
        }
    }

    private void OnEnable()
    {
        RewardPickup.OnRewardCollected += HandleRewardCollected;
    }

    private void OnDisable()
    {
        RewardPickup.OnRewardCollected -= HandleRewardCollected;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // =========================================
    // REWARD PICKUP
    // =========================================

    private void HandleRewardCollected(
        RewardPickup.RewardType type,
        int amount)
    {
        if (type != RewardPickup.RewardType.Gold)
            return;

        // Coin collection already plays Coins_Collect
        // through SoundManager's reward event listener.
        AddGoldInternal(amount, false);
    }

    // =========================================
    // GOLD
    // =========================================

    // Use this for daily rewards, gifts, bonuses,
    // and other gold rewards.
    public void AddGold(int amount)
    {
        AddGoldInternal(amount, true);
    }

    private void AddGoldInternal(int amount, bool playRewardSound)
    {
        if (amount <= 0)
            return;

        TotalGold += amount;

        SaveGold();

        OnGoldChanged?.Invoke(TotalGold);

        if (playRewardSound && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayCoinsReward();
        }

        Debug.Log("Total Gold: " + TotalGold);
    }

    public bool SpendGold(int amount)
    {
        if (amount <= 0 || TotalGold < amount)
            return false;

        TotalGold -= amount;

        SaveGold();

        OnGoldChanged?.Invoke(TotalGold);

        Debug.Log("Gold Spent: " + amount);

        return true;
    }

    private void SaveGold()
    {
        PlayerPrefs.SetInt(GOLD_KEY, TotalGold);
        PlayerPrefs.Save();
    }

    public void ResetGold()
    {
        TotalGold = startingGold;

        SaveGold();

        OnGoldChanged?.Invoke(TotalGold);
    }

    // =========================================
    // GEMS
    // =========================================

    public void AddGems(int amount)
    {
        if (amount <= 0)
            return;

        TotalGems += amount;

        SaveGems();

        OnGemsChanged?.Invoke(TotalGems);

        Debug.Log("Total Gems: " + TotalGems);
    }

    public bool SpendGems(int amount)
    {
        if (amount <= 0 || TotalGems < amount)
            return false;

        TotalGems -= amount;

        SaveGems();

        OnGemsChanged?.Invoke(TotalGems);

        Debug.Log("Gems Spent: " + amount);

        return true;
    }

    private void SaveGems()
    {
        PlayerPrefs.SetInt(GEMS_KEY, TotalGems);
        PlayerPrefs.Save();
    }

    public void ResetGems()
    {
        TotalGems = startingGems;

        SaveGems();

        OnGemsChanged?.Invoke(TotalGems);
    }

    // =========================================
    // RESET ALL CURRENCIES
    // =========================================

    public void ResetAllCurrencies()
    {
        ResetGold();
        ResetGems();

        Debug.Log("All currencies reset.");
    }
}
