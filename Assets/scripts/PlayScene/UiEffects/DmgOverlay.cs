using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DamageOverlayUI : MonoBehaviour
{
    public Image overlay;
    public float flashAlpha = 0.6f;
    public float flashDuration = 0.15f;

    void Awake()
    {
        if (overlay == null)
            overlay = GetComponent<Image>();

        overlay.color = new Color(1, 0, 0, 0);
    }

    public void Flash()
    {
        overlay.DOKill();

        overlay.color = new Color(1, 0, 0, 0);
        overlay.DOFade(flashAlpha, flashDuration)
               .SetLoops(2, LoopType.Yoyo);
    }
}
