using UnityEngine;
using DG.Tweening;

public class PlayerFlash : MonoBehaviour
{
    public SpriteRenderer sprite;
    public float flashTime = 0.1f;

    void Awake()
    {
        if (sprite == null)
            sprite = GetComponent<SpriteRenderer>();
    }

    public void FlashRed()
    {
        sprite.DOColor(Color.red, flashTime)
              .SetLoops(2, LoopType.Yoyo);
    }
}
