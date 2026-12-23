using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Owns the game state, score, pause flow and end of the match.</summary>
[DefaultExecutionOrder(-50)]
public class GameManager : MonoBehaviour
{
    private const float ResultDelay = 0.8f;

    [SerializeField] private WaveSpawner waveSpawner;
    [SerializeField] private TurretHealth turretHealth;
    [SerializeField] private HudController hud;
    [SerializeField] private UIPanel pausePanel;
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private GameOverPanel gameOverPanel;

    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; }
    public int Score { get; private set; }

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        State = GameState.Playing;
    }

    private void OnEnable()
    {
        waveSpawner.EnemyKilled += OnEnemyKilled;
        waveSpawner.BossDefeated += OnBossDefeated;
        turretHealth.Damaged += hud.DamageTurretHealth;
        turretHealth.Died += OnTurretDied;
        settingsPanel.Closed += OnSettingsClosed;
    }

    private void OnDisable()
    {
        waveSpawner.EnemyKilled -= OnEnemyKilled;
        waveSpawner.BossDefeated -= OnBossDefeated;
        turretHealth.Damaged -= hud.DamageTurretHealth;
        turretHealth.Died -= OnTurretDied;
        settingsPanel.Closed -= OnSettingsClosed;
    }

    private void Start()
    {
        hud.ShowTurretHealth(turretHealth.CurrentHealth, turretHealth.MaxHealth);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (settingsPanel.IsOpen) settingsPanel.Close();
        else TogglePause();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        if (Instance == this) Instance = null;
    }

    public void TogglePause()
    {
        if (State == GameState.Playing) Pause();
        else if (State == GameState.Paused) Resume();
    }

    public void Pause()
    {
        if (State != GameState.Playing || SceneLoader.IsLoading) return;

        State = GameState.Paused;
        Time.timeScale = 0f;
        hud.SetPauseButtonEnabled(false);
        pausePanel.Open();
    }

    public void Resume()
    {
        if (State != GameState.Paused || SceneLoader.IsLoading) return;

        State = GameState.Playing;
        Time.timeScale = 1f;
        hud.SetPauseButtonEnabled(true);
        pausePanel.Close();
    }

    public void OpenSettings()
    {
        if (State != GameState.Paused || SceneLoader.IsLoading) return;

        pausePanel.SetInteractable(false);
        settingsPanel.Open();
    }

    public void Restart()
    {
        SceneLoader.Load(SceneLoader.Game);
    }

    public void GoToMainMenu()
    {
        SceneLoader.Load(SceneLoader.MainMenu);
    }

    private void OnSettingsClosed()
    {
        if (pausePanel.IsOpen) pausePanel.SetInteractable(true);
    }

    private void OnEnemyKilled(Enemy enemy)
    {
        Score += enemy.ScoreValue;
        hud.SetScore(Score);
    }

    private void OnBossDefeated()
    {
        EndGame(true);
    }

    private void OnTurretDied()
    {
        EndGame(false);
    }

    private void EndGame(bool victory)
    {
        if (State == GameState.Ended) return;

        State = GameState.Ended;
        waveSpawner.StopSpawning();
        if (victory) waveSpawner.ClearEnemies();
        hud.ShowBossBar(false);
        hud.SetPauseButtonEnabled(false);

        // Let the last explosion play before freezing the scene.
        DOVirtual.DelayedCall(ResultDelay, () =>
        {
            Time.timeScale = 0f;
            gameOverPanel.Show(victory, Score);
        }, ignoreTimeScale: true).SetLink(gameObject);
    }
}
