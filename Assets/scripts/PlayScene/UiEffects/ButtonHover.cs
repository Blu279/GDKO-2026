using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class UIButtonHoverTween : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    public float hoverScale = 1.1f;
    public float duration = 0.15f;

    Vector3 baseScale;

    void Start()
    {

        baseScale = transform.localScale;
        AudioManager.Instance.PlayBGM(AudioManager.Instance.menuBgm);

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOScale(baseScale * hoverScale, duration)
            .SetEase(Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOScale(baseScale, duration)
            .SetEase(Ease.OutBack);
    }
}
