
using UnityEngine;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gameplayHUD;
    [SerializeField] private GameObject settingsPanel;

    [Header("TopBar")]
    [SerializeField] private GameObject topBar;

    [Header("Shop")]
    [SerializeField] private GameObject shopPanel;

    [Header("Gameplay References")]
    [SerializeField] private GameObject gameplayRoot;
    [SerializeField] private GameRestartManager gameRestartManager;
    [SerializeField] private DragonPlayerSpawner dragonPlayerSpawner;

    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    private GameStateManager gameStateManager;

    private bool isSubscribed;
    private bool hasEnteredGameplay;
    private bool isStartingGame;

    private GameStateManager.GameState previousState =
        GameStateManager.GameState.MainMenu;

    private void OnEnable()
    {
        if (playButton != null)
            playButton.onClick.AddListener(StartGame);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OpenSettings);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
    }

    private void Start()
    {
        gameStateManager = GameStateManager.Instance;

        if (gameStateManager == null)
        {
            Debug.LogError(
                "MainMenuController: GameStateManager not found!",
                this
            );
            return;
        }

        gameStateManager.OnGameStateChanged += HandleGameStateChanged;
        isSubscribed = true;

        previousState = gameStateManager.CurrentState;

        HandleGameStateChanged(gameStateManager.CurrentState);
    }

    private void OnDisable()
    {
        if (playButton != null)
            playButton.onClick.RemoveListener(StartGame);

        if (settingsButton != null)
            settingsButton.onClick.RemoveListener(OpenSettings);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(QuitGame);

        if (isSubscribed && gameStateManager != null)
        {
            gameStateManager.OnGameStateChanged -=
                HandleGameStateChanged;

            isSubscribed = false;
        }
    }

    // =========================================
    // PLAY BUTTON
    // =========================================

    public void StartGame()
    {
        if (isStartingGame)
            return;

        if (gameStateManager == null ||
            gameStateManager.CurrentState !=
            GameStateManager.GameState.MainMenu)
            return;

        if (dragonPlayerSpawner == null)
        {
            Debug.LogError("DragonPlayerSpawner is missing!");
            return;
        }

        if (MeatManager.Instance == null)
        {
            Debug.LogError("MeatManager is missing!");
            return;
        }

        if (!MeatManager.Instance.HasEnoughMeat)
        {
            Debug.Log("Not enough meat!");
            return;
        }

        isStartingGame = true;

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        // Spawn selected dragon.
        bool spawnSuccessful =
            dragonPlayerSpawner.SpawnSelectedDragon();

        if (!spawnSuccessful ||
            !dragonPlayerSpawner.HasSpawnedDragon())
        {
            Debug.LogError("Gameplay dragon could not be spawned!");
            isStartingGame = false;
            return;
        }

        // Spend meat only after successful spawning.
        if (!MeatManager.Instance.TrySpendBattleMeat())
        {
            isStartingGame = false;
            return;
        }

        gameStateManager.SetState(
            GameStateManager.GameState.Playing
        );

        hasEnteredGameplay = true;
        isStartingGame = false;

        Debug.Log("Gameplay started.");
    }

    // =========================================
    // SETTINGS
    // =========================================

    private void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // =========================================
    // QUIT
    // =========================================

    private void QuitGame()
    {
        Application.Quit();
    }

    // =========================================
    // GAME STATE
    // =========================================

    private void HandleGameStateChanged(
        GameStateManager.GameState newState)
    {
        GameStateManager.GameState oldState = previousState;
        previousState = newState;

        bool isMainMenu =
            newState == GameStateManager.GameState.MainMenu;

        if (isMainMenu)
        {
            if (hasEnteredGameplay &&
                gameRestartManager != null)
            {
                gameRestartManager.PrepareForMainMenu();
            }

            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(true);

            if (gameplayHUD != null)
                gameplayHUD.SetActive(false);

            if (gameplayRoot != null)
                gameplayRoot.SetActive(false);

            // TopBar visible in Main Menu and Shop.
            if (topBar != null)
                topBar.SetActive(true);

            return;
        }

        // Gameplay, Pause, Defeat and Victory.
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (gameplayHUD != null)
            gameplayHUD.SetActive(true);

        if (gameplayRoot != null)
            gameplayRoot.SetActive(true);

        // Hide TopBar during gameplay.
        if (topBar != null)
            topBar.SetActive(false);

        // Hide Shop when entering gameplay.
        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (oldState == GameStateManager.GameState.MainMenu &&
            newState == GameStateManager.GameState.Playing &&
            hasEnteredGameplay &&
            gameRestartManager != null)
        {
            gameRestartManager.ResumeAfterMainMenu();
        }

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }
}
