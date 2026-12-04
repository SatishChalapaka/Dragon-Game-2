
using System;
using UnityEngine;

public class DailyRewardManager : MonoBehaviour
{
    public static DailyRewardManager Instance { get; private set; }

    [Serializable]
    public class DailyReward
    {
        [Header("Reward Amounts")]
        [Min(0)] public int goldAmount;
        [Min(0)] public int gemAmount;
    }

    [Header("Seven Daily Rewards")]
    [SerializeField]
    private DailyReward[] rewards =
    {
        new DailyReward { goldAmount = 100, gemAmount = 0 },
        new DailyReward { goldAmount = 150, gemAmount = 5 },
        new DailyReward { goldAmount = 200, gemAmount = 0 },
        new DailyReward { goldAmount = 250, gemAmount = 10 },
        new DailyReward { goldAmount = 300, gemAmount = 0 },
        new DailyReward { goldAmount = 400, gemAmount = 15 },
        new DailyReward { goldAmount = 750, gemAmount = 25 }
    };

    private const string NextDayKey = "DragonFury_DailyReward_NextDay";
    private const string LastClaimDateKey = "DragonFury_DailyReward_LastClaim";
    private const string LastClaimedDayKey = "DragonFury_DailyReward_LastClaimedDay";

    public event Action OnDailyRewardUpdated;

    public int NextRewardDay { get; private set; }
    public int LastClaimedDay { get; private set; }
    public bool CanClaimToday { get; private set; }

    public int TotalDays => rewards.Length;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (rewards == null || rewards.Length != 7)
        {
            Debug.LogError("DailyRewardManager: Exactly 7 rewards are required!", this);
            enabled = false;
            return;
        }

        NextRewardDay = Mathf.Clamp(
            PlayerPrefs.GetInt(NextDayKey, 1), 1, 7);

        LastClaimedDay = Mathf.Clamp(
            PlayerPrefs.GetInt(LastClaimedDayKey, 0), 0, 7);

        RefreshClaimStatus();
    }

    private void OnEnable()
    {
        if (rewards != null && rewards.Length == 7)
            RefreshClaimStatus();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
            RefreshClaimStatus();
    }

    public void RefreshClaimStatus()
    {
        if (rewards == null || rewards.Length != 7)
            return;

        string today = DateTime.Now.ToString("yyyyMMdd");
        string lastClaimDate = PlayerPrefs.GetString(LastClaimDateKey, "");

        CanClaimToday = lastClaimDate != today;

        OnDailyRewardUpdated?.Invoke();
    }

    public int GetGoldReward(int day)
    {
        if (day < 1 || day > rewards.Length)
            return 0;

        return rewards[day - 1].goldAmount;
    }

    public int GetGemReward(int day)
    {
        if (day < 1 || day > rewards.Length)
            return 0;

        return rewards[day - 1].gemAmount;
    }

    public bool IsDayClaimed(int day)
    {
        if (day < 1 || day > 7)
            return false;

        if (!CanClaimToday)
            return day <= LastClaimedDay;

        return day < NextRewardDay;
    }

    public bool IsCurrentRewardDay(int day)
    {
        return day == NextRewardDay && CanClaimToday;
    }

    // Keeps compatibility with other scripts calling ClaimReward().
    public bool ClaimReward()
    {
        return ClaimReward(NextRewardDay);
    }

    // Claims only the day that the player actually taps.
    public bool ClaimReward(int requestedDay)
    {
        RefreshClaimStatus();

        if (!CanClaimToday)
        {
            Debug.Log("Daily reward already claimed today.");
            return false;
        }

        if (requestedDay != NextRewardDay)
        {
            Debug.LogWarning(
                $"You can only claim Day {NextRewardDay} right now!");

            return false;
        }

        if (GoldManager.Instance == null)
        {
            Debug.LogError("DailyRewardManager: GoldManager not found!");
            return false;
        }

        int claimedDay = NextRewardDay;

        int goldAmount = GetGoldReward(claimedDay);
        int gemAmount = GetGemReward(claimedDay);

        if (goldAmount <= 0 && gemAmount <= 0)
        {
            Debug.LogError($"Day {claimedDay} has no rewards!");
            return false;
        }

        if (goldAmount > 0)
            GoldManager.Instance.AddGold(goldAmount);

        if (gemAmount > 0)
            GoldManager.Instance.AddGems(gemAmount);

        LastClaimedDay = claimedDay;

        string today = DateTime.Now.ToString("yyyyMMdd");

        PlayerPrefs.SetString(LastClaimDateKey, today);
        PlayerPrefs.SetInt(LastClaimedDayKey, LastClaimedDay);

        if (claimedDay >= 7)
        {
            NextRewardDay = 1;
            Debug.Log("7-DAY REWARD CYCLE COMPLETED! Starting again.");
        }
        else
        {
            NextRewardDay = claimedDay + 1;
        }

        PlayerPrefs.SetInt(NextDayKey, NextRewardDay);
        PlayerPrefs.Save();

        Debug.Log(
            $"DAILY REWARD CLAIMED: DAY {claimedDay}\n" +
            $"Gold: {goldAmount}\n" +
            $"Gems: {gemAmount}"
        );

        RefreshClaimStatus();

        return true;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
