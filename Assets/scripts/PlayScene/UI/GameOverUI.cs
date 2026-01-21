using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    public PlayerStats player;
    public GameObject gameOverPanel;

    void Start()
    {
        Debug.Log("Gameover called");
        gameOverPanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);

        Time.timeScale = 0f; // pause game
    }
}
