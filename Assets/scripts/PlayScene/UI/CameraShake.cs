using UnityEngine;
using DG.Tweening;

public class CameraShake : MonoBehaviour
{
    public float duration = 0.2f;
    public float strength = 0.2f;

    Vector3 originalPos;
    Tween shakeTween;

    void Awake()
    {
        originalPos = transform.localPosition;
    }

    public void Shake()
    {
        shakeTween?.Kill();

        transform.localPosition = originalPos;
        shakeTween = transform.DOShakePosition(
            duration,
            strength,
            vibrato: 20,
            randomness: 90,
            snapping: false,
            fadeOut: true
        );
    }
}
