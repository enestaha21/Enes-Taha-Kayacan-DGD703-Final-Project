using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class SplashController : MonoBehaviour
{
    [Header("UI References")]
    public RectTransform titleRect;
    public TMP_Text statusText;
    public TMP_Text percentText;
    public Image loadingBarFill;

    [Header("Settings")]
    public float loadDuration = 2.2f;
    public string nextSceneName = "MainMenu";

    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        // Başlangıç durumları
        _canvasGroup.alpha = 0f;
        loadingBarFill.fillAmount = 0f;
        if (titleRect) titleRect.localScale = Vector3.one * 0.8f;

        // 1. Ekran fade-in + Başlık pop-in
        _canvasGroup.DOFade(1f, 0.5f);
        if (titleRect)
            titleRect.DOScale(Vector3.one, 0.7f).SetEase(Ease.OutBack);

        // 2. Bar dolumu + Yüzde sayacı
        DOVirtual.Float(0f, 1f, loadDuration, value =>
        {
            loadingBarFill.fillAmount = value;
            if (percentText) percentText.text = $"{Mathf.RoundToInt(value * 100)}%";
        })
        .SetDelay(0.4f)
        .SetEase(Ease.InOutQuad)
        .OnComplete(OnLoadComplete);
    }

    private void OnLoadComplete()
    {
        if (statusText) statusText.text = "SYSTEM READY";

        // 3. Bar zıplaması + Fade-out geçiş
        loadingBarFill.transform.parent.DOPunchScale(Vector3.one * 0.12f, 0.3f, 6, 0.5f)
            .OnComplete(() =>
            {
                _canvasGroup.DOFade(0f, 0.4f)
                    .SetDelay(0.2f)
                    .OnComplete(() => SceneManager.LoadScene(nextSceneName));
            });
    }
}
