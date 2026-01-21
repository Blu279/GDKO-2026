using TMPro;
using UnityEngine;

public class ScoreTextUI : MonoBehaviour
{
    public PlayerStats player;
    public TMP_Text scoreText;

    void Start()
    {
        if (player == null)
            player = FindAnyObjectByType<PlayerStats>();

        if (scoreText == null)
            scoreText = GetComponent<TMP_Text>();

        player.OnScoreChanged += UpdateScore;
        UpdateScore(player.score, player.score);
    }

    void UpdateScore(int oldScore, int newScore)
    {
        scoreText.text = $"{newScore}";
    }

    void OnDestroy()
    {
        if (player != null)
            player.OnScoreChanged -= UpdateScore;
    }
}
