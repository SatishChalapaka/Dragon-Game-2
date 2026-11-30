
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DragonCardUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button cardButton;
    [SerializeField] private Image dragonIcon;
    [SerializeField] private TMP_Text dragonNameText;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private TMP_Text equippedText;
    [SerializeField] private Image cardBackground;

    [Header("Unlock UI")]
    [SerializeField] private GameObject unlockSection;
    [SerializeField] private TMP_Text goldPriceText;
    [SerializeField] private Button purchaseButton;
    [SerializeField] private TMP_Text purchaseButtonText;

    [Header("Card Colors")]
    [SerializeField]
    private Color selectedColor =
        new Color(0.3f, 1f, 0.2f);

    [SerializeField] private Color normalColor = Color.white;

    private DragonData dragonData;

    private Action<DragonData> onSelected;
    private Action<DragonData> onPurchase;

    public DragonData Data => dragonData;

    private void Awake()
    {
        if (cardButton == null)
            cardButton = GetComponent<Button>();
    }

    // =========================================
    // CARD SETUP
    // =========================================

    public void Setup(
        DragonData data,
        bool isUnlocked,
        bool isSelected,
        Action<DragonData> selectionCallback)
    {
        Setup(
            data,
            isUnlocked,
            isSelected,
            0,
            selectionCallback,
            null
        );
    }

    public void Setup(
        DragonData data,
        bool isUnlocked,
        bool isSelected,
        int goldPrice,
        Action<DragonData> selectionCallback,
        Action<DragonData> purchaseCallback)
    {
        dragonData = data;

        onSelected = selectionCallback;
        onPurchase = purchaseCallback;

        if (dragonData == null)
            return;

        if (dragonNameText != null)
            dragonNameText.text = dragonData.dragonName;

        if (dragonIcon != null)
        {
            dragonIcon.sprite = dragonData.dragonIcon;
            dragonIcon.enabled = dragonData.dragonIcon != null;
            dragonIcon.preserveAspect = true;
        }

        bool locked = !isUnlocked;

        if (lockIcon != null)
            lockIcon.SetActive(locked);

        if (equippedText != null)
        {
            equippedText.gameObject.SetActive(
                isUnlocked && isSelected
            );
        }

        if (cardBackground != null)
        {
            cardBackground.color = isSelected
                ? selectedColor
                : normalColor;
        }

        if (unlockSection != null)
            unlockSection.SetActive(locked);

        if (goldPriceText != null)
            goldPriceText.text = goldPrice.ToString("N0");

        if (purchaseButtonText != null)
            purchaseButtonText.text = "PURCHASE";

        // Card selection.
        if (cardButton != null)
        {
            cardButton.interactable = true;

            cardButton.onClick.RemoveListener(HandleCardClick);
            cardButton.onClick.AddListener(HandleCardClick);
        }

        // Purchase button inside the card.
        if (purchaseButton != null)
        {
            purchaseButton.onClick.RemoveListener(
                HandlePurchaseClick
            );

            purchaseButton.onClick.AddListener(
                HandlePurchaseClick
            );

            purchaseButton.interactable = locked;
        }
    }

    // =========================================
    // CARD CLICK
    // =========================================

    private void HandleCardClick()
    {
        if (dragonData == null)
            return;

        onSelected?.Invoke(dragonData);
    }

    // =========================================
    // PURCHASE CLICK
    // =========================================

    private void HandlePurchaseClick()
    {
        if (dragonData == null)
            return;

        onPurchase?.Invoke(dragonData);
    }

    // =========================================
    // CLEANUP
    // =========================================

    private void OnDestroy()
    {
        if (cardButton != null)
            cardButton.onClick.RemoveListener(HandleCardClick);

        if (purchaseButton != null)
        {
            purchaseButton.onClick.RemoveListener(
                HandlePurchaseClick
            );
        }
    }
}
