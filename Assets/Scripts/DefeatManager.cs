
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
        if (playerDeathHandler != null)
            playerDeathHandler.PlayerDied += ShowDefeat;
    }

    private void OnDisable()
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
            return;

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
            return;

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

        // Remember that Play should restart after Defeat.
        gameRestartManager.MarkRestartAfterDefeat();

        gameStateManager.SetState(
            GameStateManager.GameState.MainMenu
        );
    }
}
