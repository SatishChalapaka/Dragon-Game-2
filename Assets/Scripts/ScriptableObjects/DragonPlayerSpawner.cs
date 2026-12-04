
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

        if (gameplayRoot == null || spawnPoint == null)
        {
            Debug.LogError(
                "DragonPlayerSpawner: Gameplay Root or Spawn Point is missing!"
            );
            return false;
        }

        // Clear previous dragon references.
        if (enemySpawner != null)
            enemySpawner.ClearDragon();

        if (gameRestartManager != null)
            gameRestartManager.ClearDragonReferences();

        if (backgroundScroller != null)
            backgroundScroller.ClearDragon();

        // Destroy previous dragon.
        if (currentDragon != null)
        {
            Destroy(currentDragon);
            currentDragon = null;
        }

        // Spawn selected dragon.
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

        // ==========================================
        // APPLY BASE HEALTH FROM DRAGON DATA
        // ==========================================

        health.SetBaseMaxHealth(dragonData.maxHealth);

        Debug.Log(
            $"DRAGON BASE HEALTH APPLIED: {dragonData.dragonName}\n" +
            $"DragonData Max Health: {dragonData.maxHealth}\n" +
            $"Current Max Health: {health.MaxHealth}"
        );

        // ==========================================
        // APPLY DRAGON UPGRADES
        // ==========================================

        DragonUpgradeManager upgradeManager =
            DragonUpgradeManager.Instance;

        if (upgradeManager != null)
        {
            string dragonID = dragonData.dragonID;

            int upgradeLevel =
                upgradeManager.GetUpgradeLevel(dragonID);

            float healthBonus =
                upgradeManager.GetHealthBonus(dragonID);

            float fireRateBonus =
                upgradeManager.GetFireRateBonus(dragonID);

            float damageBonus =
                upgradeManager.GetDamageBonus(dragonID);

            health.SetUpgradeBonus(healthBonus);

            DragonWeapon weapon =
                currentDragon.GetComponentInChildren<DragonWeapon>(true);

            if (weapon != null)
            {
                weapon.SetUpgradeBonuses(
                    fireRateBonus,
                    damageBonus
                );

                Debug.Log(
                    $"DRAGON UPGRADES APPLIED: {dragonData.dragonName}\n" +
                    $"Upgrade Level: {upgradeLevel}\n" +
                    $"Max Health: {health.MaxHealth}\n" +
                    $"Fire Rate: {weapon.CurrentFireRate}\n" +
                    $"Damage Bonus: +{damageBonus}"
                );
            }
            else
            {
                Debug.LogError(
                    "DragonPlayerSpawner: DragonWeapon not found!",
                    currentDragon
                );
            }
        }
        else
        {
            Debug.LogWarning(
                "DragonPlayerSpawner: DragonUpgradeManager not found. " +
                "Dragon spawned without upgrades."
            );
        }

        // ==========================================
        // CONNECT GAMEPLAY MANAGERS
        // ==========================================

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

        // ==========================================
        // NOTIFY WAVE MANAGER
        // ==========================================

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

        // ==========================================
        // CONNECT GAMEPLAY UI AFTER WAVE SETUP
        // ==========================================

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

        if (healthImpactPanel != null)
        {
            healthImpactPanel.SetPlayerHealth(health);

            Debug.Log(
                "Dragon HealthImpactPanel connected successfully."
            );
        }
        else
        {
            Debug.LogError(
                "DragonPlayerSpawner: HealthImpactPanel is not assigned!"
            );
        }

        Debug.Log(
            $"GAMEPLAY DRAGON SPAWNED: {dragonData.dragonName}\n" +
            $"Base Health: {dragonData.maxHealth}\n" +
            $"Final Max Health: {health.MaxHealth}\n" +
            $"Final Current Health: {health.CurrentHealth}"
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
