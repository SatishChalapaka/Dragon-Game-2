
using UnityEngine;

public class GameRestartManager : MonoBehaviour
{
    [Header("Gameplay References")]
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private ObjectPoolManager poolManager;

    [Header("Dragon References")]
    [SerializeField] private DragonMovement dragonMovement;
    [SerializeField] private DragonRotation dragonRotation;
    [SerializeField] private Health dragonHealth;
    [SerializeField] private PlayerDeathHandler playerDeathHandler;

    private bool isRestarting;
    private bool restartAfterDefeat;

    // =========================================
    // RUNTIME DRAGON REFERENCES
    // =========================================

    public void SetDragonReferences(
        DragonMovement movement,
        DragonRotation rotation,
        Health health,
        PlayerDeathHandler deathHandler)
    {
        dragonMovement = movement;
        dragonRotation = rotation;
        dragonHealth = health;
        playerDeathHandler = deathHandler;

        Debug.Log("GameRestartManager: Dragon references assigned.");
    }

    public void ClearDragonReferences()
    {
        dragonMovement = null;
        dragonRotation = null;
        dragonHealth = null;
        playerDeathHandler = null;

        Debug.Log("GameRestartManager: Dragon references cleared.");
    }

    // =========================================
    // MAIN MENU
    // =========================================

    public void PrepareForMainMenu()
    {
        if (waveManager != null)
            waveManager.PrepareForMainMenu();

        ClearTransientGameplayObjects();

        Debug.Log("Gameplay objects cleared before Main Menu.");
    }

    public void MarkRestartAfterDefeat()
    {
        restartAfterDefeat = true;
    }

    public void ResumeAfterMainMenu()
    {
        if (restartAfterDefeat)
        {
            restartAfterDefeat = false;

            ResetDragon();

            if (waveManager != null)
                waveManager.RestartAfterDefeat();

            Debug.Log("Gameplay restarted after Defeat.");
            return;
        }

        if (waveManager != null)
            waveManager.ResumeAfterMainMenu();
    }

    // =========================================
    // RETRY
    // =========================================

    public void RestartGame()
    {
        if (isRestarting)
            return;

        if (GameStateManager.Instance == null)
        {
            Debug.LogError("GameStateManager instance is missing!");
            return;
        }

        if (dragonHealth == null ||
            dragonMovement == null ||
            dragonRotation == null ||
            playerDeathHandler == null)
        {
            Debug.LogError(
                "GameRestartManager: Runtime dragon references are missing!"
            );

            return;
        }

        isRestarting = true;

        // Stop the old wave coroutine and clear enemies.
        if (waveManager != null)
            waveManager.PrepareForMainMenu();

        ClearTransientGameplayObjects();

        // Restore the same dragon.
        ResetDragon();

        restartAfterDefeat = false;

        // Resume gameplay time.
        GameStateManager.Instance.SetState(
            GameStateManager.GameState.Playing
        );

        // Restart the same wave.
        if (waveManager != null)
            waveManager.RestartAfterDefeat();

        Debug.Log("Current wave restarted after Retry.");

        isRestarting = false;
    }

    // =========================================
    // RESET DRAGON
    // =========================================

    private void ResetDragon()
    {
        if (playerDeathHandler != null)
            playerDeathHandler.ResetDeathState();

        if (dragonMovement != null)
            dragonMovement.ResetMovement();

        if (dragonRotation != null)
            dragonRotation.ResetRotation();

        if (dragonHealth != null)
            dragonHealth.ResetHealth();
    }

    // =========================================
    // CLEAR GAMEPLAY OBJECTS
    // =========================================

    private void ClearTransientGameplayObjects()
    {
        if (poolManager != null)
            poolManager.ReturnAllActiveObjects();

        if (enemySpawner != null)
            enemySpawner.ClearFormations();
    }
}
