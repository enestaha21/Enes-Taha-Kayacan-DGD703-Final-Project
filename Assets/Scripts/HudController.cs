using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Updates the in-game HUD and plays its feedback tweens.</summary>
public class HudController : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text timerCaptionText;
    [SerializeField] private TMP_Text timerText;

    [Header("Turret HP")]
    [SerializeField] private RectTransform turretHpBar;
    [SerializeField] private Image turretHpFill;
    [SerializeField] private TMP_Text turretHpText;
    [SerializeField] private Color healthyColor = Color.cyan;
    [SerializeField] private Color dangerColor = Color.red;
    [SerializeField, Range(0f, 1f)] private float dangerThreshold = 0.35f;

    [Header("Boss HP")]
    [SerializeField] private CanvasGroup bossHpBar;
    [SerializeField] private Image bossHpFill;

    [Header("Pause")]
    [SerializeField] private Button pauseButton;

    private Vector2 turretHpBarPosition;
    private int shownSeconds = -1;

    private void Awake()
    {
        turretHpBarPosition = turretHpBar.anchoredPosition;
        turretHpFill.fillAmount = 1f;
        turretHpFill.color = healthyColor;
        bossHpFill.fillAmount = 1f;
        bossHpBar.alpha = 0f;
        scoreText.text = "0";
    }

    public void SetScore(int score)
    {
        scoreText.text = score.ToString();
        PunchText(scoreText, 0.25f);
    }

    public void SetWave(string label)
    {
        waveText.text = label;
        PunchText(waveText, 0.35f);
    }

    public void SetTimer(string caption, float seconds)
    {
        timerCaptionText.text = caption;

        int wholeSeconds = Mathf.CeilToInt(seconds);
        if (wholeSeconds == shownSeconds) return;

        shownSeconds = wholeSeconds;
        timerText.text = $"{wholeSeconds / 60:00}:{wholeSeconds % 60:00}";
    }

    public void ShowTurretHealth(int current, int max)
    {
        turretHpText.text = $"{current} / {max}";
    }

    public void DamageTurretHealth(int current, int max)
    {
        ShowTurretHealth(current, max);

        float normalized = current / (float)max;
        turretHpFill.DOKill();
        turretHpFill.DOFillAmount(normalized, 0.35f).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
        turretHpFill.color = normalized <= dangerThreshold ? dangerColor : healthyColor;

        // Reset first so overlapping shakes can never drift the bar.
        turretHpBar.DOKill();
        turretHpBar.anchoredPosition = turretHpBarPosition;
        turretHpBar.DOShakeAnchorPos(0.35f, 16f, 25).SetUpdate(true).SetLink(gameObject);
    }

    public void ShowBossBar(bool visible)
    {
        bossHpBar.DOKill();
        bossHpBar.DOFade(visible ? 1f : 0f, 0.4f).SetUpdate(true).SetLink(gameObject);
    }

    public void SetBossHealth(float normalized)
    {
        bossHpFill.DOKill();
        bossHpFill.DOFillAmount(normalized, 0.2f).SetUpdate(true).SetLink(gameObject);
    }

    public void SetPauseButtonEnabled(bool value)
    {
        pauseButton.interactable = value;
    }

    private void PunchText(TMP_Text text, float strength)
    {
        text.transform.DOKill();
        text.transform.localScale = Vector3.one;
        text.transform.DOPunchScale(Vector3.one * strength, 0.3f, 8, 0.8f).SetUpdate(true).SetLink(gameObject);
    }
}
