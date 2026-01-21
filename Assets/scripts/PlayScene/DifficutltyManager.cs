using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class DifficultyManager : MonoBehaviour
{
    [Header("References")]
    public PlayerStats player;

    [Header("Difficulty Tiers")]
    public List<DifficultyTier> tiers = new();

    DifficultyTier currentTier;
    public DifficultyTier CurrentTier => currentTier;

    void Awake()
    {
        if (player == null)
            player = FindAnyObjectByType<PlayerStats>();

        // sort tiers theo maxScore tăng dần
        tiers.Sort((a, b) => a.maxScore.CompareTo(b.maxScore));
        UpdateTier();
    }

    void Start()
    {
        UpdateTier();
        player.OnScoreChanged += (delta, current) => UpdateTier();
        Debug.Log("Tier" + currentTier.ToString());
                AudioManager.Instance.PlayBGM(AudioManager.Instance.playBgm);

    }

    void UpdateTier()
    {
        int total = player.score;

        foreach (var tier in tiers)
        {
            if (total <= tier.maxScore)
            {
                currentTier = tier;
                Debug.Log($"[Difficulty] Changed to tier <= {tier.maxScore}");
                return;
            }
        }

        currentTier = tiers[^1];
    }

    // ========= PUBLIC API =========

    public float GetSpawnInterval()
    {
        return Random.Range(
            currentTier.minSpawnInterval,
            currentTier.maxSpawnInterval
        );
    }

    public float GetObstacleSpeedMultiplier()
    {
        return currentTier.speedMultiplier;
    }

    public int GetTasteCount()
    {
        return Random.Range(
            currentTier.minTasteCount,
            currentTier.maxTasteCount + 1
        );
    }

    public int GetPointByPercent()
    {
        float percent = Random.Range(
            currentTier.minPercent,
            currentTier.maxPercent
        )/100;

        return Mathf.Max(
            1,
            Mathf.RoundToInt(player.TotalPoint * percent)
        );
    }
}
