using System;
using UnityEngine;

[System.Serializable]
public class DifficultyTier
{
    [Header("Score")]
    public int maxScore;

    [Header("Taste Count")]
    public int minTasteCount;
    public int maxTasteCount;

    [Header("Point Scale (%)")]
    [Tooltip("Phần trăm * tổng điểm player")]
    public float minPercent;
    public float maxPercent;

    [Header("Obstacle Spawn")]
    [Tooltip("Thời gian spawn (giây)")]
    public float minSpawnInterval;
    public float maxSpawnInterval;

    [Header("Obstacle Speed")]
    [Tooltip("Nhân vào speed gốc của obstacle")]
    public float speedMultiplier = 1f;

    [Range(0f, 1f)]
    public float pointObstacleChance;
}

