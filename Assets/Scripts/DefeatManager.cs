
using UnityEngine;

public class DefeatManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerDeathHandler playerDeathHandler;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private GameRestartManager gameRestartManager;

    private bool hasShownDefeat;
    private GameStateManager gameStateManager;

    private void Awake()
    {
        gameStateManager = GameStateManager.Instance;

        if (defeatPanel != null)
            defeatPanel.SetActive(false);
    }

    private void OnEnable()
    {
        SubscribeToDeathHandler();
    }

    private void OnDisable()
    {
        UnsubscribeFromDeathHandler();
    }

    public void SetPlayerDeathHandler(PlayerDeathHandler handler)
    {
        UnsubscribeFromDeathHandler();

        playerDeathHandler = handler;

        SubscribeToDeathHandler();

        hasShownDefeat = false;

        Debug.Log("DefeatManager: Runtime player death handler assigned.");
    }

    private void SubscribeToDeathHandler()
    {
        if (playerDeathHandler != null)
            playerDeathHandler.PlayerDied += ShowDefeat;
    }

    private void UnsubscribeFromDeathHandler()
    {
        if (playerDeathHandler != null)
            playerDeathHandler.PlayerDied -= ShowDefeat;
    }

    private void ShowDefeat()
    {
        if (hasShownDefeat)
            return;

        hasShownDefeat = true;

        if (gameStateManager == null)
            gameStateManager = GameStateManager.Instance;

        if (gameStateManager == null)
        {
            Debug.LogError("DefeatManager: GameStateManager missing!");
            return;
        }

        gameStateManager.SetState(
            GameStateManager.GameState.GameOver
        );

        if (defeatPanel != null)
            defeatPanel.SetActive(true);

        Debug.Log("Defeat panel displayed.");
    }

    public void Retry()
    {
        if (gameRestartManager == null)
        {
            Debug.LogError("DefeatManager: GameRestartManager missing!");
            return;
        }

        if (defeatPanel != null)
            defeatPanel.SetActive(false);

        hasShownDefeat = false;

        gameRestartManager.RestartGame();
    }

    public void ReturnToMainMenu()
    {
        if (gameStateManager == null)
            gameStateManager = GameStateManager.Instance;

        if (gameStateManager == null ||
            gameRestartManager == null)
            return;

        if (defeatPanel != null)
            defeatPanel.SetActive(false);

        hasShownDefeat = false;

        gameRestartManager.MarkRestartAfterDefeat();

        gameStateManager.SetState(
            GameStateManager.GameState.MainMenu
        );
    }
}
