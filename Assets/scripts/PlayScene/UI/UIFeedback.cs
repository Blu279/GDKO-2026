using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIFeedback : MonoBehaviour
{
    public PlayerStats player;

    [Header("Texts")]
    public TMP_Text hpText;
    public TMP_Text scoreText;

    [Header("Popup Prefab")]
    public FloatingText popupPrefab;
    void OnEnable()
    {
        player.OnHpChanged += OnHpChanged;
        player.OnScoreChanged += OnScoreChanged;
    }

    void OnDisable()
    {
        player.OnHpChanged -= OnHpChanged;
        player.OnScoreChanged -= OnScoreChanged;
    }

    void OnHpChanged(int newHp, int oldHp)
    {
        hpText.text = newHp.ToString();
        int delta = newHp - oldHp;
        Debug.Log($"UIFeedback: {oldHp} -> {newHp}, delta = {delta}");
        SpawnPopup(
            hpText.transform, 
            delta, 
            Color.red);
        hpText.GetComponent<UIPop>()?.Pop();
    }

    void OnScoreChanged(int delta, int current)
    {
        scoreText.text = current.ToString();

        SpawnPopup(scoreText.transform, delta, Color.yellow);
        scoreText.GetComponent<UIPop>()?.Pop();
    }

    void SpawnPopup(Transform target, int value, Color color)
    {
        if (popupPrefab == null) return;

        var pop = Instantiate(popupPrefab, target.parent);
        pop.Set(value, color, target.position);
    }
}
