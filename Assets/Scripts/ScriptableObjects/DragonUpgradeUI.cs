
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DragonUpgradeUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DragonCollectionManager collectionManager;
    [SerializeField] private DragonUpgradeManager upgradeManager;
    [SerializeField] private GoldManager goldManager;

    [Header("Upgrade Button")]
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text goldPriceText;
    [SerializeField] private TMP_Text upgradeButtonText;

    [Header("Health")]
    [SerializeField] private TMP_Text healthValueText;

    [Header("Fire Rate")]
    [SerializeField] private TMP_Text fireRateValueText;

    [Header("Damage")]
    [SerializeField] private TMP_Text damageValueText;

    private void Start()
    {
        if (collectionManager == null)
            collectionManager = DragonCollectionManager.Instance;

        if (upgradeManager == null)
            upgradeManager = DragonUpgradeManager.Instance;

        if (goldManager == null)
            goldManager = GoldManager.Instance;

        if (collectionManager == null ||
            upgradeManager == null ||
            goldManager == null ||
            upgradeButton == null)
        {
            Debug.LogError("DragonUpgradeUI references are missing!", this);
            enabled = false;
            return;
        }

        upgradeButton.onClick.AddListener(PurchaseUpgrade);

        collectionManager.OnDragonSelected += HandleDragonSelected;
        upgradeManager.OnUpgradeChanged += HandleUpgradeChanged;
        goldManager.OnGoldChanged += HandleGoldChanged;

        RefreshUI();
    }

    private void PurchaseUpgrade()
    {
        DragonData dragon = collectionManager.SelectedDragon;

        if (dragon == null)
            return;

        if (upgradeManager.TryPurchaseUpgrade(dragon.dragonID))
            RefreshUI();
    }

    private void RefreshUI()
    {
        DragonData dragon = collectionManager.SelectedDragon;

        if (dragon == null)
        {
            upgradeButton.interactable = false;

            if (goldPriceText != null)
                goldPriceText.text = "0";

            return;
        }

        string dragonID = dragon.dragonID;

        // Show the increase from the next upgrade.
        if (healthValueText != null)
{
    healthValueText.text =
        $"+{upgradeManager.GetHealthBonus(dragonID) + upgradeManager.HealthIncreasePerLevel:0.##}";
}

if (fireRateValueText != null)
{
    fireRateValueText.text =
        $"+{upgradeManager.GetFireRateBonus(dragonID) + upgradeManager.FireRateIncreasePerLevel:0.##}";
}

if (damageValueText != null)
{
    damageValueText.text =
        $"+{upgradeManager.GetDamageBonus(dragonID) + upgradeManager.DamageIncreasePerLevel:0.##}";
}

        // Get the next upgrade price.
        int price = upgradeManager.GetNextUpgradeCost(dragonID);

        if (goldPriceText != null)
            goldPriceText.text = price.ToString("N0");

        if (upgradeButtonText != null)
            upgradeButtonText.text = "UPGRADE";

        upgradeButton.interactable =
            goldManager.TotalGold >= price;
    }

    private void HandleDragonSelected(DragonData dragon)
    {
        RefreshUI();
    }

    private void HandleUpgradeChanged(string dragonID, int newLevel)
    {
        RefreshUI();
    }

    private void HandleGoldChanged(int amount)
    {
        RefreshUI();
    }

    private void OnDestroy()
    {
        if (upgradeButton != null)
            upgradeButton.onClick.RemoveListener(PurchaseUpgrade);

        if (collectionManager != null)
            collectionManager.OnDragonSelected -= HandleDragonSelected;

        if (upgradeManager != null)
            upgradeManager.OnUpgradeChanged -= HandleUpgradeChanged;

        if (goldManager != null)
            goldManager.OnGoldChanged -= HandleGoldChanged;
    }
}
