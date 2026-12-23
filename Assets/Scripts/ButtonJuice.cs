using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Click punch, hover scale and click sound for every button.</summary>
[RequireComponent(typeof(Button))]
public class ButtonJuice : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Button button;
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float punchStrength = 0.15f;

    private void OnEnable()
    {
        button.onClick.AddListener(PlayClick);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(PlayClick);
        transform.DOKill();
        transform.localScale = Vector3.one;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button.IsInteractable()) ScaleTo(hoverScale);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ScaleTo(1f);
    }

    private void PlayClick()
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOPunchScale(Vector3.one * punchStrength, 0.3f, 8, 0.8f).SetUpdate(true).SetLink(gameObject);

        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
    }

    private void ScaleTo(float scale)
    {
        transform.DOKill();
        transform.DOScale(scale, 0.15f).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
    }
}
