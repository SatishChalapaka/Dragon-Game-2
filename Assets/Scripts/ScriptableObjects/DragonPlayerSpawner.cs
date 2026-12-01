
using UnityEngine;

public class DragonPlayerSpawner : MonoBehaviour
{
    [Header("Spawn References")]
    [SerializeField] private Transform gameplayRoot;
    [SerializeField] private Transform spawnPoint;

    [Header("Gameplay Managers")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private GameRestartManager gameRestartManager;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private DefeatManager defeatManager;

    [Header("UI References")]
    [SerializeField] private DragonHealthUI dragonHealthUI;
    [SerializeField] private HealthImpactPanel healthImpactPanel;

    [Header("Environment References")]
    [SerializeField] private BackgroundScroller backgroundScroller;

    private GameObject currentDragon;
    private DragonData selectedDragon;

    private DragonCollectionManager collectionManager;

    private void Start()
    {
        collectionManager = DragonCollectionManager.Instance;

        if (collectionManager == null)
        {
            Debug.LogError(
                "DragonPlayerSpawner: DragonCollectionManager not found!",
                this
            );
            return;
        }

        collectionManager.OnDragonSelected += HandleDragonSelected;

        selectedDragon = collectionManager.SelectedDragon;

        Debug.Log("DragonPlayerSpawner initialized.");
    }

    private void OnDestroy()
    {
        if (collectionManager != null)
        {
            collectionManager.OnDragonSelected -= HandleDragonSelected;
        }
    }

    private void HandleDragonSelected(DragonData dragonData)
    {
        if (dragonData == null)
            return;

        selectedDragon = dragonData;

        // Replace the gameplay dragon only if one already exists.
        if (currentDragon != null)
        {
            SpawnDragon(selectedDragon);
        }
    }

    public bool SpawnSelectedDragon()
    {
        if (collectionManager == null)
            collectionManager = DragonCollectionManager.Instance;

        if (collectionManager == null)
        {
            Debug.LogError(
                "DragonPlayerSpawner: DragonCollectionManager is missing!"
            );
            return false;
        }

        selectedDragon = collectionManager.SelectedDragon;

        if (selectedDragon == null)
        {
            Debug.LogError(
                "DragonPlayerSpawner: No dragon is selected!"
            );
            return false;
        }

        return SpawnDragon(selectedDragon);
    }

    private bool SpawnDragon(DragonData dragonData)
    {
        if (dragonData == null)
        {
            Debug.LogError("DragonPlayerSpawner: DragonData is null!");
            return false;
        }

        if (dragonData.dragonPrefab == null)
        {
            Debug.LogError(
                "DragonPlayerSpawner: Dragon prefab is missing for " +
                dragonData.dragonName
            );
            return false;
        }

        if (gameplayRoot == null)
        {
            Debug.LogError(
                "DragonPlayerSpawner: Gameplay Root is not assigned!"
            );
            return false;
        }

        if (spawnPoint == null)
        {
            Debug.LogError(
                "DragonPlayerSpawner: Spawn Point is not assigned!"
            );
            return false;
        }

        // Clear references to the previous dragon.
        if (enemySpawner != null)
            enemySpawner.ClearDragon();

        if (gameRestartManager != null)
            gameRestartManager.ClearDragonReferences();

        if (backgroundScroller != null)
            backgroundScroller.ClearDragon();

        // Destroy the previous gameplay dragon.
        if (currentDragon != null)
        {
            Destroy(currentDragon);
            currentDragon = null;
        }

        // Spawn the selected dragon.
        currentDragon = Instantiate(
            dragonData.dragonPrefab,
            spawnPoint.position,
            spawnPoint.rotation,
            gameplayRoot
        );

        currentDragon.name = dragonData.dragonName;

        // Get dragon components.
        DragonMovement movement =
            currentDragon.GetComponent<DragonMovement>();

        DragonRotation rotation =
            currentDragon.GetComponent<DragonRotation>();

        Health health =
            currentDragon.GetComponent<Health>();

        PlayerDeathHandler deathHandler =
            currentDragon.GetComponent<PlayerDeathHandler>();

        // Validate required components.
        if (movement == null ||
            rotation == null ||
            health == null ||
            deathHandler == null)
        {
            Debug.LogError(
                "DragonPlayerSpawner: Dragon prefab is missing required " +
                "components. Required: DragonMovement, DragonRotation, " +
                "Health and PlayerDeathHandler.",
                currentDragon
            );

            Destroy(currentDragon);
            currentDragon = null;

            return false;
        }

        // Connect the health UI.
        if (dragonHealthUI != null)
        {
            dragonHealthUI.Initialize(health);
        }
        else
        {
            Debug.LogError(
                "DragonPlayerSpawner: DragonHealthUI is not assigned!"
            );
        }

        // Connect the health impact panel.
        if (healthImpactPanel != null)
        {
            healthImpactPanel.SetPlayerHealth(health);

            Debug.Log("Dragon HealthImpactPanel connected successfully.");
        }
        else
        {
            Debug.LogError(
                "DragonPlayerSpawner: HealthImpactPanel is not assigned!"
            );
        }

        // Connect the enemy spawner.
        if (enemySpawner != null)
        {
            enemySpawner.SetDragon(currentDragon.transform);
        }
        else
        {
            Debug.LogError(
                "DragonPlayerSpawner: EnemySpawner is not assigned!"
            );
        }

        // Connect the restart manager.
        if (gameRestartManager != null)
        {
            gameRestartManager.SetDragonReferences(
                movement,
                rotation,
                health,
                deathHandler
            );
        }
        else
        {
            Debug.LogError(
                "DragonPlayerSpawner: GameRestartManager is not assigned!"
            );
        }

        // Connect the defeat manager to the runtime dragon.
        if (defeatManager != null)
        {
            defeatManager.SetPlayerDeathHandler(deathHandler);
        }
        else
        {
            Debug.LogError(
                "DragonPlayerSpawner: DefeatManager is not assigned!"
            );
        }

        // Connect the background scrolling system.
        if (backgroundScroller != null)
        {
            backgroundScroller.SetDragon(currentDragon.transform);
        }
        else
        {
            Debug.LogError(
                "DragonPlayerSpawner: BackgroundScroller is not assigned!"
            );
        }

        // Notify the wave manager that the dragon is ready.
        if (waveManager != null)
        {
            waveManager.SetGameplayReady();
        }
        else
        {
            Debug.LogError(
                "DragonPlayerSpawner: WaveManager is not assigned!"
            );
        }

        Debug.Log(
            "Gameplay dragon spawned successfully: " +
            dragonData.dragonName
        );

        return true;
    }

    public GameObject GetCurrentDragon()
    {
        return currentDragon;
    }

    public bool HasSpawnedDragon()
    {
        return currentDragon != null;
    }
}
