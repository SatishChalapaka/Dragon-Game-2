
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class DailyRewardUI : MonoBehaviour
{
    [Header("Daily Reward Manager")]
    [SerializeField] private DailyRewardManager rewardManager;

    [Header("Open / Close Panel")]
    [SerializeField] private Button openDailyRewardButton;
    [SerializeField] private GameObject dailyRewardPanel;
    [SerializeField] private Button closeDailyRewardButton;

    [Header("7 Day Cards")]
    [SerializeField] private Button[] dayCardButtons;
    [SerializeField] private TMP_Text[] dayTexts;
    [SerializeField] private TMP_Text[] goldAmountTexts;
    [SerializeField] private TMP_Text[] gemAmountTexts;
    [SerializeField] private TMP_Text[] rewardStatusTexts;

    [Header("Claim Button")]
    [SerializeField] private Button claimButton;

    [Header("Top Information Text - Optional")]
    [SerializeField] private TMP_Text informationText;

    private int selectedDay;

    private UnityAction[] cardActions;

    private void Start()
    {
        if (rewardManager == null)
            rewardManager = DailyRewardManager.Instance;

        if (rewardManager == null)
        {
            Debug.LogError("DailyRewardUI: DailyRewardManager not found!", this);
            enabled = false;
            return;
        }

        if (dailyRewardPanel == null ||
            openDailyRewardButton == null ||
            claimButton == null)
        {
            Debug.LogError("DailyRewardUI: Required UI references are missing!", this);
            enabled = false;
            return;
        }

        if (dayCardButtons == null || dayCardButtons.Length != 7)
        {
            Debug.LogError("DailyRewardUI: Assign exactly 7 day card buttons!", this);
            enabled = false;
            return;
        }

        // Hide the panel when the game starts.
        dailyRewardPanel.SetActive(false);

        // Main open button.
        openDailyRewardButton.onClick.AddListener(OpenDailyRewardPanel);

        // Close button.
        if (closeDailyRewardButton != null)
            closeDailyRewardButton.onClick.AddListener(CloseDailyRewardPanel);

        // Register the seven card buttons.
        cardActions = new UnityAction[7];

        for (int i = 0; i < 7; i++)
        {
            int day = i + 1;

            if (dayCardButtons[i] == null)
                continue;

            cardActions[i] = () => SelectDay(day);

            dayCardButtons[i].onClick.AddListener(cardActions[i]);
        }

        claimButton.onClick.AddListener(ClaimSelectedReward);

        rewardManager.OnDailyRewardUpdated += RefreshUI;

        RefreshUI();
    }

    private void OpenDailyRewardPanel()
    {
        rewardManager.RefreshClaimStatus();

        selectedDay = rewardManager.CanClaimToday
            ? rewardManager.NextRewardDay
            : 0;

        dailyRewardPanel.SetActive(true);

        RefreshUI();
    }

    private void CloseDailyRewardPanel()
    {
        dailyRewardPanel.SetActive(false);
    }

    private void SelectDay(int day)
    {
        if (!rewardManager.IsCurrentRewardDay(day))
            return;

        selectedDay = day;

        RefreshUI();
    }

    private void ClaimSelectedReward()
    {
        if (selectedDay <= 0)
        {
            Debug.Log("No available reward selected!");
            return;
        }

        bool success = rewardManager.ClaimReward(selectedDay);

        if (success)
        {
            Debug.Log($"DAY {selectedDay} REWARD CLAIMED!");

            selectedDay = 0;

            dailyRewardPanel.SetActive(false);

            RefreshUI();
        }
    }

    private void RefreshUI()
    {
        if (rewardManager == null)
            return;

        for (int i = 0; i < 7; i++)
        {
            int day = i + 1;

            // Day label.
            if (dayTexts != null &&
                i < dayTexts.Length &&
                dayTexts[i] != null)
            {
                dayTexts[i].text = $"DAY {day}";
            }

            // Gold amount.
            if (goldAmountTexts != null &&
                i < goldAmountTexts.Length &&
                goldAmountTexts[i] != null)
            {
                int gold = rewardManager.GetGoldReward(day);

                goldAmountTexts[i].text =
                    gold > 0 ? gold.ToString("N0") : "-";
            }

            // Gem amount.
            if (gemAmountTexts != null &&
                i < gemAmountTexts.Length &&
                gemAmountTexts[i] != null)
            {
                int gems = rewardManager.GetGemReward(day);

                gemAmountTexts[i].text =
                    gems > 0 ? gems.ToString("N0") : "-";
            }

            // Reward status.
            if (rewardStatusTexts != null &&
                i < rewardStatusTexts.Length &&
                rewardStatusTexts[i] != null)
            {
                if (rewardManager.IsDayClaimed(day))
                    rewardStatusTexts[i].text = "CLAIMED";
                else if (rewardManager.IsCurrentRewardDay(day))
                    rewardStatusTexts[i].text = "AVAILABLE";
                else
                    rewardStatusTexts[i].text = "LOCKED";
            }

            // Only the available day can be selected.
            if (dayCardButtons[i] != null)
            {
                dayCardButtons[i].interactable =
                    rewardManager.IsCurrentRewardDay(day);
            }
        }

        // Claim button.
        bool canClaimSelectedDay =
            selectedDay > 0 &&
            rewardManager.IsCurrentRewardDay(selectedDay);

        claimButton.interactable = canClaimSelectedDay;

        // Top information message.
        if (informationText != null)
        {
            if (!rewardManager.CanClaimToday)
            {
                informationText.text =
                    "You have already claimed today's reward!";
            }
            else
            {
                informationText.text =
                    $"You can claim Day {rewardManager.NextRewardDay} reward!";
            }
        }
    }

    private void OnDestroy()
    {
        if (openDailyRewardButton != null)
            openDailyRewardButton.onClick.RemoveListener(OpenDailyRewardPanel);

        if (closeDailyRewardButton != null)
            closeDailyRewardButton.onClick.RemoveListener(CloseDailyRewardPanel);

        if (claimButton != null)
            claimButton.onClick.RemoveListener(ClaimSelectedReward);

        if (cardActions != null && dayCardButtons != null)
        {
            for (int i = 0; i < cardActions.Length; i++)
            {
                if (i < dayCardButtons.Length &&
                    dayCardButtons[i] != null &&
                    cardActions[i] != null)
                {
                    dayCardButtons[i].onClick.RemoveListener(cardActions[i]);
                }
            }
        }

        if (rewardManager != null)
            rewardManager.OnDailyRewardUpdated -= RefreshUI;
    }
}
