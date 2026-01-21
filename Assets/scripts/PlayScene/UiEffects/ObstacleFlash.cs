using UnityEngine;
using DG.Tweening;

public class ObstacleFlash : MonoBehaviour
{
    public SpriteRenderer sprite;
    public float flashTime = 0.08f;

    void Awake()
    {
        if (sprite == null)
            sprite = GetComponent<SpriteRenderer>();
    }

    public void FlashWhite()
    {
        sprite.DOColor(Color.white, flashTime)
              .SetLoops(2, LoopType.Yoyo);
    }
}
