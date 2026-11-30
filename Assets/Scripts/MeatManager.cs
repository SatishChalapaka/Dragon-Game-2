
using System;
using System.Collections;
using UnityEngine;

public class MeatManager : MonoBehaviour
{
    public static MeatManager Instance { get; private set; }

    [Header("Meat Settings")]
    [SerializeField, Min(1)] private int maximumMeat = 100;
    [SerializeField, Min(0)] private int startingMeat = 100;

    [Header("Battle Cost")]
    [SerializeField, Min(1)] private int meatPerBattle = 5;

    [Header("Regeneration")]
    [SerializeField, Min(1)] private int secondsPerMeat = 60;

    private const string MEAT_KEY = "DragonFury_TotalMeat";
    private const string LAST_REGEN_TIME_KEY = "DragonFury_LastMeatRegenTime";

    public int CurrentMeat { get; private set; }

    public int MaximumMeat => maximumMeat;

    public int MeatPerBattle => meatPerBattle;

    public int SecondsUntilNextMeat { get; private set; }

    public bool HasEnoughMeat =>
        CurrentMeat >= meatPerBattle;

    public event Action<int, int> OnMeatChanged;
    public event Action<int> OnMeatTimerChanged;

    private Coroutine regenerationRoutine;

    // =========================================
    // INITIALIZATION
    // =========================================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadMeat();
    }

    private void Start()
    {
        NotifyMeatChanged();

        regenerationRoutine = StartCoroutine(
            MeatRegenerationRoutine()
        );
    }

    private void OnDestroy()
    {
        if (regenerationRoutine != null)
            StopCoroutine(regenerationRoutine);

        if (Instance == this)
            Instance = null;
    }

    // =========================================
    // LOAD AND SAVE
    // =========================================

    private void LoadMeat()
    {
        CurrentMeat = PlayerPrefs.GetInt(
            MEAT_KEY,
            startingMeat
        );

        CurrentMeat = Mathf.Clamp(
            CurrentMeat,
            0,
            maximumMeat
        );

        long currentTime = GetCurrentTimestamp();

        string savedTimestamp = PlayerPrefs.GetString(
            LAST_REGEN_TIME_KEY,
            string.Empty
        );

        long lastRegenTime;

        if (!long.TryParse(savedTimestamp, out lastRegenTime))
        {
            lastRegenTime = currentTime;
        }

        // Calculate regeneration while the game was closed.
        ApplyOfflineRegeneration(
            currentTime,
            lastRegenTime
        );

        SaveMeat();

        Debug.Log(
            "Meat Loaded: " +
            CurrentMeat + "/" + maximumMeat
        );
    }

    private void SaveMeat()
    {
        PlayerPrefs.SetInt(
            MEAT_KEY,
            CurrentMeat
        );

        PlayerPrefs.Save();
    }

    private long GetCurrentTimestamp()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    // =========================================
    // OFFLINE REGENERATION
    // =========================================

    private void ApplyOfflineRegeneration(
        long currentTime,
        long lastRegenTime)
    {
        if (CurrentMeat >= maximumMeat)
        {
            CurrentMeat = maximumMeat;
            SaveLastRegenTime(currentTime);
            return;
        }

        // Protect against an invalid future timestamp.
        if (lastRegenTime > currentTime)
        {
            lastRegenTime = currentTime;
        }

        long elapsedSeconds =
            currentTime - lastRegenTime;

        long regeneratedMeat =
            elapsedSeconds / secondsPerMeat;

        if (regeneratedMeat > 0)
        {
            CurrentMeat = Mathf.Min(
                maximumMeat,
                CurrentMeat + (int)Math.Min(
                    regeneratedMeat,
                    int.MaxValue
                )
            );

            if (CurrentMeat >= maximumMeat)
            {
                SaveLastRegenTime(currentTime);
            }
            else
            {
                long updatedTimestamp =
                    lastRegenTime +
                    regeneratedMeat * secondsPerMeat;

                SaveLastRegenTime(updatedTimestamp);
            }
        }
        else
        {
            SaveLastRegenTime(lastRegenTime);
        }
    }

    private void SaveLastRegenTime(long timestamp)
    {
        PlayerPrefs.SetString(
            LAST_REGEN_TIME_KEY,
            timestamp.ToString()
        );

        PlayerPrefs.Save();
    }

    // =========================================
    // MEAT REGENERATION
    // =========================================

    private IEnumerator MeatRegenerationRoutine()
    {
        WaitForSecondsRealtime wait =
            new WaitForSecondsRealtime(1f);

        while (true)
        {
            yield return wait;

            UpdateMeatRegeneration();
        }
    }

    private void UpdateMeatRegeneration()
    {
        if (CurrentMeat >= maximumMeat)
        {
            SecondsUntilNextMeat = 0;
            NotifyTimerChanged();
            return;
        }

        long currentTime = GetCurrentTimestamp();

        long lastRegenTime;

        string savedTimestamp = PlayerPrefs.GetString(
            LAST_REGEN_TIME_KEY,
            currentTime.ToString()
        );

        if (!long.TryParse(savedTimestamp, out lastRegenTime))
        {
            lastRegenTime = currentTime;
        }

        ApplyOfflineRegeneration(
            currentTime,
            lastRegenTime
        );

        UpdateTimer();

        NotifyTimerChanged();
    }

    private void UpdateTimer()
    {
        if (CurrentMeat >= maximumMeat)
        {
            SecondsUntilNextMeat = 0;
            return;
        }

        long currentTime = GetCurrentTimestamp();

        long lastRegenTime = long.Parse(
            PlayerPrefs.GetString(
                LAST_REGEN_TIME_KEY,
                currentTime.ToString()
            )
        );

        long elapsed =
            currentTime - lastRegenTime;

        int remaining =
            secondsPerMeat - (int)(elapsed % secondsPerMeat);

        SecondsUntilNextMeat = remaining;
    }

    // =========================================
    // SPEND MEAT
    // =========================================

    public bool TrySpendBattleMeat()
    {
        return SpendMeat(meatPerBattle);
    }

    public bool SpendMeat(int amount)
    {
        if (amount <= 0)
            return false;

        if (CurrentMeat < amount)
        {
            Debug.Log("Not enough meat!");

            return false;
        }

        // Update regeneration before spending.
        UpdateMeatRegeneration();

        CurrentMeat -= amount;

        // Start a fresh regeneration interval only
        // when the player was previously at maximum.
        if (CurrentMeat < maximumMeat)
        {
            string savedTimestamp = PlayerPrefs.GetString(
                LAST_REGEN_TIME_KEY,
                GetCurrentTimestamp().ToString()
            );

            if (CurrentMeat + amount >= maximumMeat)
            {
                SaveLastRegenTime(GetCurrentTimestamp());
            }
        }

        SaveMeat();

        UpdateTimer();

        NotifyMeatChanged();
        NotifyTimerChanged();

        Debug.Log(
            "Meat Spent: " + amount +
            " | Remaining: " + CurrentMeat
        );

        return true;
    }

    // =========================================
    // ADD MEAT
    // =========================================

    public void AddMeat(int amount)
    {
        if (amount <= 0)
            return;

        int previousMeat = CurrentMeat;

        CurrentMeat = Mathf.Min(
            maximumMeat,
            CurrentMeat + amount
        );

        if (CurrentMeat >= maximumMeat)
        {
            SaveLastRegenTime(GetCurrentTimestamp());
        }

        SaveMeat();

        UpdateTimer();

        if (previousMeat != CurrentMeat)
            NotifyMeatChanged();

        NotifyTimerChanged();
    }

    // =========================================
    // UI EVENTS
    // =========================================

    private void NotifyMeatChanged()
    {
        OnMeatChanged?.Invoke(
            CurrentMeat,
            maximumMeat
        );
    }

    private void NotifyTimerChanged()
    {
        OnMeatTimerChanged?.Invoke(
            SecondsUntilNextMeat
        );
    }

    // =========================================
    // APPLICATION PAUSE / FOCUS
    // =========================================

    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            UpdateMeatRegeneration();
            SaveMeat();
        }
        else
        {
            UpdateMeatRegeneration();
            NotifyMeatChanged();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            UpdateMeatRegeneration();
            SaveMeat();
        }
        else
        {
            UpdateMeatRegeneration();
            NotifyMeatChanged();
        }
    }

    // =========================================
    // TESTING
    // =========================================

    public void ResetMeat()
    {
        CurrentMeat = startingMeat;

        SaveMeat();
        SaveLastRegenTime(GetCurrentTimestamp());

        UpdateTimer();

        NotifyMeatChanged();
        NotifyTimerChanged();

        Debug.Log("Meat Reset: " + CurrentMeat);
    }
}
