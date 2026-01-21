using UnityEngine;
using DG.Tweening;

public class UIPop : MonoBehaviour
{
    public void Pop()
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
        transform.DOScale(1.25f, 0.1f).SetEase(Ease.OutBack)
                 .OnComplete(() => transform.DOScale(1f, 0.1f));
    }
}
