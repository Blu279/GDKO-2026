using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PointObstacle : ObstacleBase
{
    [Header("Generated Data")]
    public Dictionary<TasteType, int> obstacleTastes = new();

    [Header("UI")]
    public Transform tasteContainer;
    public TasteItem tasteItemPrefab;

    DifficultyManager difficulty;

    public SpriteRenderer sprite;
    public Sprite passedSprite;

    protected override void Awake()
    {
        difficulty = FindAnyObjectByType<DifficultyManager>();
        if (sprite == null)
        sprite = GetComponent<SpriteRenderer>();
        base.Awake();
    }

    // ======================
    // PLAYER HIT
    // ======================
    public override void OnHitPlayer(PlayerStats player)
    {
        int passCount = 0;

        foreach (var pair in obstacleTastes)
        {
            int playerValue = GetPlayerTaste(player, pair.Key);
            if (playerValue >= pair.Value)
                passCount++;
        }

        float passRate = (float)passCount / obstacleTastes.Count;

        if (passRate >= 0.5f)
        {
            player.AddScore(1);
            ChangeToPassedState();
            Debug.Log("PASS → +1 SCORE");
                        AudioManager.Instance.PlaySFX(AudioManager.Instance.pass);

        }
        else
        {
            player.TakeDamage(1);
            Debug.Log("FAIL → -1 HP");
            GetComponent<ObstacleFlash>()?.FlashWhite();
                        AudioManager.Instance.PlaySFX(AudioManager.Instance.fail);

        }
    }

    // ======================
    // GENERATE DATA
    // ======================
    public void Generate(PlayerStats player)
    {
        obstacleTastes.Clear();

        int tasteCount = difficulty.GetTasteCount();
        float percent   = difficulty.GetPointByPercent();

        int basePoint = CalculateBasePoint(player);
        int finalPoint = Mathf.Max(1, Mathf.RoundToInt(basePoint * percent));

        List<TasteType> pool = new()
        {
            TasteType.Sweet,
            TasteType.Salty,
            TasteType.Sour,
            TasteType.Bitter,
            TasteType.Umami
        };

        for (int i = 0; i < tasteCount; i++)
        {
            TasteType type = pool[Random.Range(0, pool.Count)];
            pool.Remove(type);

            int point = Mathf.Max(1, finalPoint + Random.Range(-1, 2));
            obstacleTastes[type] = point;
        }

        BuildTasteUI(player);
    }

    // ======================
    // UI
    // ======================
    void BuildTasteUI(PlayerStats player)
    {
        foreach (Transform c in tasteContainer)
            Destroy(c.gameObject);

        foreach (var pair in obstacleTastes)
        {
            TasteItem item = Instantiate(tasteItemPrefab, tasteContainer);
            int playerValue = GetPlayerTaste(player, pair.Key);

            item.Setup(
                pair.Key,
                pair.Value,
                playerValue
            );
        }
    }

    // ======================
    // HELPERS
    // ======================
    int GetPlayerTaste(PlayerStats player, TasteType type)
    {
        return type switch
        {
            TasteType.Sweet  => player.sweet,
            TasteType.Salty  => player.salty,
            TasteType.Sour   => player.sour,
            TasteType.Bitter => player.bitter,
            TasteType.Umami  => player.umami,
            _ => 0
        };
    }

    int CalculateBasePoint(PlayerStats player)
    {
        int sum = 0;
        int count = 0;

        if (player.sweet  > 0) { sum += player.sweet;  count++; }
        if (player.salty  > 0) { sum += player.salty;  count++; }
        if (player.sour   > 0) { sum += player.sour;   count++; }
        if (player.bitter > 0) { sum += player.bitter; count++; }
        if (player.umami  > 0) { sum += player.umami;  count++; }

        return count == 0 ? 1 : Mathf.RoundToInt((float)sum / count);
    }

    void ChangeToPassedState()
    {
        if (passedSprite != null)
            sprite.sprite = passedSprite;

        // tránh hit lại
        GetComponent<Collider2D>().enabled = false;

        // optional: fade hoặc pop
        sprite.transform
            .DOScale(1.1f, 0.15f)
            .SetLoops(2, LoopType.Yoyo);
    }

}
