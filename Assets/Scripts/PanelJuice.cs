using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class PanelJuice : MonoBehaviour
{
    [SerializeField] private float duration = 0.25f;
    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        transform.DOKill();
        _canvasGroup.DOKill();

        transform.localScale = Vector3.one * 0.85f;
        _canvasGroup.alpha = 0f;

        transform.DOScale(Vector3.one, duration).SetEase(Ease.OutBack).SetUpdate(true);
        _canvasGroup.DOFade(1f, duration).SetUpdate(true);
    }

    private void OnDisable()
    {
        transform.DOKill();
        _canvasGroup.DOKill();
    }
}
