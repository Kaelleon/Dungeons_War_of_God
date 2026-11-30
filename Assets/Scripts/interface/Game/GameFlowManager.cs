using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    public enum GameState { Countdown, Playing, Paused, ChoosingItem, GameOver }

    private int savedRank = -1;

    [Header("Referencias")]
    [SerializeField] private ArcadeGameLoop gameLoop;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private GameFlowUI ui;
    [SerializeField] private CharacterData fallbackCharacter; //para probar la escena Game (ej: Thor.asset)

    [Header("Configuración")]
    [SerializeField] private int countdownSeconds = 3;
    [SerializeField] private float deathSlowMoSeconds = 1.2f;
    [SerializeField] private string menuScene = "Menu";
    [SerializeField] private string characterSelectScene = "CharacterSelect";
    [SerializeField] private PlayerVisuals playerVisuals;
    [SerializeField] private PlayerAbilities playerAbilities;

    public GameState State { get; private set; } = GameState.Countdown;

    private CharacterData character;
    private bool isLoading;

    private void Awake()
    {
        Time.timeScale = 1f; //por si venimos de una pausa
        SetPlayerControl(false);
        AudioListener.pause = false;
    }

    private void OnEnable() => playerHealth.OnDied += HandlePlayerDied;
    private void OnDisable() => playerHealth.OnDied -= HandlePlayerDied;

    private IEnumerator Start()
    {
        ui.NameSubmitted += ConfirmPlayerName;
        character = GameSession.SelectedCharacter != null ? GameSession.SelectedCharacter : fallbackCharacter;
        GameSession.SelectedCharacter = character;
        ApplyCharacterStats(character);
        yield return ui.PlayIntro(character, countdownSeconds);

        State = GameState.Playing;
        SetPlayerControl(true);
        gameLoop.StartGame();
    }

    private void ApplyCharacterStats(CharacterData data)
    {
        playerVisuals.Apply(data);
        playerAbilities.Setup(data);
        playerHealth.Initialize(data);

        playerMovement.SpeedMultiplier = data.moveSpeedMultiplier;

        PlayerDash dash = playerMovement.GetComponent<PlayerDash>();
        if (dash != null) dash.EvasionMultiplier = data.evasionMultiplier;

        foreach (ShooterBase shooter in playerMovement.GetComponentsInChildren<ShooterBase>(true))
        {
            shooter.AttackSpeedMultiplier = data.attackSpeedMultiplier;
            shooter.AttackDamage = data.attackPoints;
        }
        //attackPoints (daño de Bullet) y evasionMultiplier (dash) se conectan cuando existan esos sistemas

        // El ataque cuerpo a cuerpo recibe daño y velocidad del personaje
        MeleeAttack melee = playerMovement.GetComponentInChildren<MeleeAttack>(true);
        if (melee != null)
        {
            melee.HitDelay = data.attackHitDelay;
            melee.AttackSpeedMultiplier = data.attackSpeedMultiplier;
            melee.AttackDamage = data.attackPoints;
        }

        // Cada personaje usa melee o disparo a distancia según su estilo
        AttackStyleSwitcher.Apply(playerMovement.transform, data.attackStyle);
    }

    private void SetPlayerControl(bool enabled)
    {
        playerMovement.CanMove = enabled;
        ShooterBase.AttacksEnabled = enabled;
        if (!enabled) playerMovement.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (State == GameState.Playing) Pause();
        else if (State == GameState.Paused) Resume();
    }

    public void Pause()
    {
        if (State != GameState.Playing) return;
        State = GameState.Paused;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        SetPlayerControl(false);
        ui.ShowPause(true);
    }

    public void Resume()
    {
        if (State != GameState.Paused) return;
        State = GameState.Playing;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SetPlayerControl(true);
        ui.ShowPause(false);
    }

    private void HandlePlayerDied()
    {
        if (State == GameState.GameOver) return;
        State = GameState.GameOver;

        gameLoop.TriggerGameOver();
        SetPlayerControl(false);
        StartCoroutine(GameOverSequence());
    }

    private IEnumerator GameOverSequence()
    {
        GameResult result = gameLoop.BuildResult();
        int previousBest = HighScoreService.BestScore;
        savedRank = HighScoreService.Submit(result.score); // se guarda ya, con el último nombre usado
        bool isNewRecord = result.score > previousBest;

        Time.timeScale = 0.25f; // cámara lenta de muerte
        yield return new WaitForSecondsRealtime(deathSlowMoSeconds);
        Time.timeScale = 0f;

        ui.ShowGameOver(result, previousBest, isNewRecord, savedRank, HighScoreService.LastName);
    }

    public void ConfirmPlayerName(string playerName)
    {
        if (savedRank >= 0) HighScoreService.Rename(savedRank, playerName);
    }

    //botones
    public void Retry() => LoadScene(SceneManager.GetActiveScene().name);
    public void ChangeCharacter() => LoadScene(characterSelectScene);
    public void BackToMenu() => LoadScene(menuScene);

    private void LoadScene(string sceneName)
    {
        if (isLoading) return;
        isLoading = true;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(sceneName);
        ConfirmPlayerName(ui.CurrentNameInput);
    }
}