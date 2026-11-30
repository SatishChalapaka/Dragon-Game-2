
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

    public void RestartGame()
    {
        if (isRestarting)
            return;

        if (GameStateManager.Instance == null)
        {
            Debug.LogError("GameStateManager instance is missing!");
            return;
        }

        isRestarting = true;

        if (waveManager != null)
            waveManager.PrepareForMainMenu();

        ClearTransientGameplayObjects();

        ResetDragon();

        GameStateManager.Instance.SetState(
            GameStateManager.GameState.Playing
        );

        if (waveManager != null)
            waveManager.RestartAfterDefeat();

        Debug.Log("Current wave restarted.");

        isRestarting = false;
    }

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

    private void ClearTransientGameplayObjects()
    {
        if (poolManager != null)
            poolManager.ReturnAllActiveObjects();

        if (enemySpawner != null)
            enemySpawner.ClearFormations();
    }
}
