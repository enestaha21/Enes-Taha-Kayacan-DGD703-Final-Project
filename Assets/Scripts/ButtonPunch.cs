using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private float punchScale = 0.15f;
    [SerializeField] private float duration = 0.25f;

    private Button _button;
    private Vector3 _originalScale;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _originalScale = transform.localScale;
        _button.onClick.AddListener(PlayPunch);
    }

    private void PlayPunch()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayButtonClick();

        transform.DOKill();
        transform.localScale = _originalScale;
        transform.DOPunchScale(Vector3.one * punchScale, duration, 6, 0.5f).SetUpdate(true);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
