using DG.Tweening;
using UnityEngine;

/// <summary>Slow, endless breathing loop for the main menu title.</summary>
public class TitleBreathing : MonoBehaviour
{
    [SerializeField] private float targetScale = 1.05f;
    [SerializeField] private float duration = 1.8f;

    private void Start()
    {
        transform.DOScale(targetScale, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}
