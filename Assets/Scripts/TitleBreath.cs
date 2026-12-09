using UnityEngine;
using DG.Tweening;

public class TitleBreath : MonoBehaviour
{
    [SerializeField] private float targetScale = 1.06f;
    [SerializeField] private float duration = 1.5f;

    private void Start()
    {
        transform.DOScale(transform.localScale * targetScale, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
