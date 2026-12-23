using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Plays the title entrance, fills the loading bar and opens the main menu.</summary>
public class SplashController : MonoBehaviour
{
    [SerializeField] private CanvasGroup titleGroup;
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private float loadDuration = 2.5f;

    private void Start()
    {
        Time.timeScale = 1f;
        titleGroup.alpha = 0f;
        titleGroup.transform.localScale = Vector3.one * 0.6f;
        loadingBarFill.fillAmount = 0f;
        ShowProgress();

        titleGroup.DOFade(1f, 0.6f).SetUpdate(true).SetLink(gameObject);
        titleGroup.transform.DOScale(1f, 0.8f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);

        DOTween.Sequence()
            .Append(loadingBarFill.DOFillAmount(1f, loadDuration).SetEase(Ease.InOutSine).OnUpdate(ShowProgress))
            .AppendCallback(() => loadingText.text = "SYSTEM READY")
            .Append(loadingBar.DOPunchScale(Vector3.one * 0.12f, 0.45f, 8, 0.8f))
            .AppendInterval(0.15f)
            .OnComplete(() => SceneLoader.Load(SceneLoader.MainMenu))
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    private void ShowProgress()
    {
        loadingText.text = $"INITIALIZING  {Mathf.RoundToInt(loadingBarFill.fillAmount * 100f)}%";
    }
}
