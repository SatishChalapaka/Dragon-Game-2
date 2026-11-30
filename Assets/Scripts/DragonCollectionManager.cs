
using System;
using System.Collections.Generic;
using UnityEngine;

public class DragonCollectionManager : MonoBehaviour
{
    public static DragonCollectionManager Instance { get; private set; }

    [Header("Dragon Collection")]
    [SerializeField] private List<DragonData> dragons =
        new List<DragonData>();

    [Header("Save Settings")]
    [SerializeField] private string selectedDragonSaveKey =
        "SelectedDragonID";

    private readonly HashSet<string> unlockedDragonIDs =
        new HashSet<string>();

    private const string UnlockedKeyPrefix = "DragonUnlocked_";

    public DragonData SelectedDragon { get; private set; }

    public IReadOnlyList<DragonData> Dragons => dragons;

    public event Action<DragonData> OnDragonSelected;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadCollection();
    }

    private void LoadCollection()
    {
        unlockedDragonIDs.Clear();

        foreach (DragonData dragon in dragons)
        {
            if (dragon == null ||
                string.IsNullOrEmpty(dragon.dragonID))
                continue;

            bool unlocked = PlayerPrefs.GetInt(
                UnlockedKeyPrefix + dragon.dragonID,
                dragon.unlockedByDefault ? 1 : 0
            ) == 1;

            if (unlocked)
                unlockedDragonIDs.Add(dragon.dragonID);
        }

        string savedDragonID = PlayerPrefs.GetString(
            selectedDragonSaveKey,
            string.Empty
        );

        DragonData savedDragon = FindDragon(savedDragonID);

        if (savedDragon != null && IsUnlocked(savedDragon))
        {
            SelectDragon(savedDragon.dragonID);
        }
        else
        {
            SelectFirstUnlockedDragon();
        }

        Debug.Log("Dragon collection loaded.");
    }

    public bool IsUnlocked(DragonData dragon)
    {
        if (dragon == null)
            return false;

        return unlockedDragonIDs.Contains(dragon.dragonID);
    }

    public bool UnlockDragon(string dragonID)
    {
        DragonData dragon = FindDragon(dragonID);

        if (dragon == null || IsUnlocked(dragon))
            return false;

        unlockedDragonIDs.Add(dragonID);

        PlayerPrefs.SetInt(
            UnlockedKeyPrefix + dragonID,
            1
        );

        PlayerPrefs.Save();

        Debug.Log(dragon.dragonName + " unlocked!");

        return true;
    }

    public bool SelectDragon(string dragonID)
    {
        DragonData dragon = FindDragon(dragonID);

        if (dragon == null || !IsUnlocked(dragon))
            return false;

        SelectedDragon = dragon;

        PlayerPrefs.SetString(
            selectedDragonSaveKey,
            dragon.dragonID
        );

        PlayerPrefs.Save();

        OnDragonSelected?.Invoke(SelectedDragon);

        Debug.Log("Selected Dragon: " + dragon.dragonName);

        return true;
    }

    private void SelectFirstUnlockedDragon()
    {
        foreach (DragonData dragon in dragons)
        {
            if (dragon != null && IsUnlocked(dragon))
            {
                SelectDragon(dragon.dragonID);
                return;
            }
        }

        SelectedDragon = null;

        Debug.LogError("No unlocked dragon found!");
    }

    private DragonData FindDragon(string dragonID)
    {
        if (string.IsNullOrEmpty(dragonID))
            return null;

        foreach (DragonData dragon in dragons)
        {
            if (dragon != null &&
                dragon.dragonID == dragonID)
                return dragon;
        }

        return null;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
