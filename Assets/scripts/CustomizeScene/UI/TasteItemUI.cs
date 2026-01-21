using UnityEngine;
using UnityEngine.UI;

public class TasteItemUI : MonoBehaviour
{
    public Text valueText;
    public Animator animator;

    void Awake()
    {
        gameObject.SetActive(false);
    }
    public void SetValue(int value)
    {
        if (value > 0)
        {
            valueText.text = $"{value}";
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
                animator.SetBool("Show", true);
            }
        }
        else
        {
            if (gameObject.activeSelf)
            {
                animator.SetBool("Show", false);
                gameObject.SetActive(false);
            }
        }
    }
}
