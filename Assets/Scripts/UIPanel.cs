using System;
using DG.Tweening;
using UnityEngine;

/// <summary>Full-screen panel that opens and closes with a scale + fade, even while time is paused.</summary>
[RequireComponent(typeof(CanvasGroup))]
public class UIPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform content;
    [SerializeField] private float openDuration = 0.35f;
    [SerializeField] private float closeDuration = 0.2f;
    [SerializeField] private float hiddenScale = 0.8f;

    public event Action Closed;

    public bool IsOpen { get; private set; }

    protected virtual void Awake()
    {
        canvasGroup.alpha = 0f;
        content.localScale = Vector3.one * hiddenScale;
        SetInteractable(false);
    }

    public virtual void Open()
    {
        if (IsOpen) return;

        IsOpen = true;
        SetInteractable(true);
        Animate(1f, 1f, openDuration, Ease.OutBack);
    }

    public virtual void Close()
    {
        if (!IsOpen) return;

        IsOpen = false;
        // Raycasts are released immediately so a fading panel never blocks what is underneath.
        SetInteractable(false);
        Animate(0f, hiddenScale, closeDuration, Ease.InQuad);
        Closed?.Invoke();
    }

    public void SetInteractable(bool value)
    {
        canvasGroup.interactable = value;
        canvasGroup.blocksRaycasts = value;
    }

    private void Animate(float alpha, float scale, float duration, Ease scaleEase)
    {
        canvasGroup.DOKill();
        content.DOKill();
        canvasGroup.DOFade(alpha, duration).SetUpdate(true).SetLink(gameObject);
        content.DOScale(scale, duration).SetEase(scaleEase).SetUpdate(true).SetLink(gameObject);
    }
}
