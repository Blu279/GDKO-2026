using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

public class FloatingText : MonoBehaviour
{
    public TMP_Text text;
    public float moveY = 30f;
    public float duration = 0.6f;

    void Start()
    {
        RectTransform rect = GetComponent<RectTransform>();
        CanvasGroup cg = gameObject.AddComponent<CanvasGroup>();

        rect.DOAnchorPosY(rect.anchoredPosition.y + moveY, duration);
        cg.DOFade(0, duration).OnComplete(() => Destroy(gameObject));
    }

    public void Set(string content, Color color)
    {
        text.text = content;
        text.color = color;
    }

    public void Set(int value, Color color, Vector3 position)
{
    string content = value > 0 ? $"{value}" : value.ToString();
    Set(content, color);
    transform.position = position;
}
}
