
using TMPro;
using UnityEngine;

public class TopBarUI : MonoBehaviour
{
    [Header("Gold UI")]
    [SerializeField] private TMP_Text goldAmount;

    [Header("Gem UI")]
    [SerializeField] private TMP_Text gemAmount;

    [Header("Food / Meat UI")]
    [SerializeField] private TMP_Text foodAmount;

    private GoldManager goldManager;
    private MeatManager meatManager;

    private void Start()
    {
        ConnectManagers();
    }

    private void OnDestroy()
    {
        DisconnectManagers();
    }

    // =========================================
    // CONNECT MANAGERS
    // =========================================

    private void ConnectManagers()
    {
        goldManager = GoldManager.Instance;
        meatManager = MeatManager.Instance;

        if (goldManager != null)
        {
            goldManager.OnGoldChanged += UpdateGold;
            goldManager.OnGemsChanged += UpdateGems;

            UpdateGold(goldManager.TotalGold);
            UpdateGems(goldManager.TotalGems);
        }
        else
        {
            Debug.LogError("TopBarUI: GoldManager not found!");
        }

        if (meatManager != null)
        {
            meatManager.OnMeatChanged += UpdateMeat;

            UpdateMeat(
                meatManager.CurrentMeat,
                meatManager.MaximumMeat
            );
        }
        else
        {
            Debug.LogError("TopBarUI: MeatManager not found!");
        }
    }

    private void DisconnectManagers()
    {
        if (goldManager != null)
        {
            goldManager.OnGoldChanged -= UpdateGold;
            goldManager.OnGemsChanged -= UpdateGems;
        }

        if (meatManager != null)
        {
            meatManager.OnMeatChanged -= UpdateMeat;
        }
    }

    // =========================================
    // UPDATE GOLD
    // =========================================

    private void UpdateGold(int amount)
    {
        if (goldAmount != null)
            goldAmount.text = amount.ToString();
    }

    // =========================================
    // UPDATE GEMS
    // =========================================

    private void UpdateGems(int amount)
    {
        if (gemAmount != null)
            gemAmount.text = amount.ToString();
    }

    // =========================================
    // UPDATE MEAT
    // =========================================

    private void UpdateMeat(int current, int maximum)
    {
        if (foodAmount != null)
        {
            foodAmount.text = current + "/" + maximum;
        }
    }
}
