using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Enemy Prefabs")]
    public GameObject standardBotPrefab;
    public GameObject fastBotPrefab;
    public GameObject heavyBotPrefab;
    public GameObject bossPrefab;
    public float spawnRadius = 16f;

    [Header("HUD UI")]
    public TMP_Text scoreText;
    public TMP_Text waveText;
    public TMP_Text timerText;
    public Image turretHPFill;
    public RectTransform turretHPBarRect;
    public GameObject bossHPPanel;
    public Image bossHPFill;

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public TMP_Text resultTitleText;
    public TMP_Text finalScoreText;

    public bool IsGameOver { get; private set; }
    public bool IsPaused { get; private set; }

    private int _score;
    private int _currentWave = 1;
    private float _waveTimer = 15f;
    private float _spawnTimer;
    private bool _bossSpawned;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (pausePanel) pausePanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (bossHPPanel) bossHPPanel.SetActive(false);
        UpdateWaveUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !IsGameOver)
            TogglePause();

        if (IsGameOver || IsPaused) return;

        // Dalga sayacı
        if (_waveTimer > 0f)
        {
            _waveTimer -= Time.deltaTime;
            timerText.text = $"00:{Mathf.CeilToInt(Mathf.Max(0, _waveTimer)):00}";

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer <= 0f)
            {
                SpawnWaveEnemy();
                _spawnTimer = _currentWave == 1 ? 1.5f : (_currentWave == 2 ? 1.1f : 0.9f);
            }
        }
        else
        {
            NextWave();
        }
    }

    private void SpawnWaveEnemy()
    {
        GameObject prefab = standardBotPrefab;
        float r = Random.value;

        if (_currentWave == 2 && r > 0.5f) prefab = fastBotPrefab;
        else if (_currentWave == 3)
        {
            if (r > 0.65f) prefab = heavyBotPrefab;
            else if (r > 0.35f) prefab = fastBotPrefab;
        }

        Vector2 circle = Random.insideUnitCircle.normalized * spawnRadius;
        Vector3 spawnPos = new Vector3(circle.x, 0.5f, circle.y);
        Instantiate(prefab, spawnPos, Quaternion.identity);
    }

    private void NextWave()
    {
        if (_currentWave == 1)
        {
            _currentWave = 2;
            _waveTimer = 20f;
            UpdateWaveUI();
        }
        else if (_currentWave == 2)
        {
            _currentWave = 3;
            _waveTimer = 30f;
            UpdateWaveUI();
        }
        else if (_currentWave == 3 && !_bossSpawned)
        {
            _bossSpawned = true;
            timerText.text = "BOSS!";
            if (bossHPPanel) bossHPPanel.SetActive(true);
            Instantiate(bossPrefab, new Vector3(0f, 1f, spawnRadius), Quaternion.identity);
        }
    }

    public void AddScore(int amount)
    {
        _score += amount;
        scoreText.text = $"SCORE: {_score:0000}";
        scoreText.transform.DOKill();
        scoreText.transform.localScale = Vector3.one;
        scoreText.transform.DOPunchScale(Vector3.one * 0.25f, 0.2f);
    }

    private void UpdateWaveUI()
    {
        waveText.text = $"WAVE {_currentWave}/3";
        waveText.transform.DOKill();
        waveText.transform.localScale = Vector3.one;
        waveText.transform.DOPunchScale(Vector3.one * 0.3f, 0.3f);
    }

    public void UpdateTurretHP(int current, int max)
    {
        if (turretHPFill) turretHPFill.fillAmount = (float)current / max;
    }

    public void ShakeHPBar()
    {
        if (turretHPBarRect) turretHPBarRect.DOShakeAnchorPos(0.25f, 10f);
    }

    public void UpdateBossHP(int current, int max)
    {
        if (bossHPFill) bossHPFill.fillAmount = Mathf.Max(0, (float)current / max);
    }

    public void OnBossDefeated() => EndGame(true);

    public void TogglePause()
    {
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;
        if (pausePanel) pausePanel.SetActive(IsPaused);
    }

    public void EndGame(bool victory)
    {
        IsGameOver = true;
        Time.timeScale = 0f;
        if (gameOverPanel)
        {
            gameOverPanel.SetActive(true);
            gameOverPanel.transform.localScale = Vector3.zero;
            gameOverPanel.transform.DOScale(Vector3.one, 0.35f).SetEase(Ease.OutBack).SetUpdate(true);
        }
        if (resultTitleText) resultTitleText.text = victory ? "VICTORY" : "DEFEAT";
        if (finalScoreText) finalScoreText.text = $"FINAL SCORE: {_score}";
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
