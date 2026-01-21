using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private SandwichData sandwichData;
    [SerializeField] DamageOverlayUI damageOverlay;

    public int sweet, salty, sour, bitter, umami;
    public int hp = 3;
    public int maxHp = 3;
    public int score = 0;

    public event System.Action<int, int> OnHpChanged;
    public event System.Action<int, int> OnScoreChanged;

    public CameraShake cameraShake;
    public UIFeedback uiFeedback;

    void Start()
    {
        Debug.Log("PlayerStats initialized with HP: " + hp);
        LoadSavedTasteInfo();
        hp = maxHp;
    }

    public void LoadSavedTasteInfo()
    {
        sweet = sandwichData.sweet;
        salty = sandwichData.salty;
        sour = sandwichData.sour;
        bitter = sandwichData.bitter;
        umami = sandwichData.umami;

        Debug.Log($"PLAYER TASTE: {sweet},{salty},{sour},{bitter},{umami}");

    }

    public int TotalPoint =>
        sweet + salty + sour + bitter + umami;

    public void AddScore(int value)
    {
        Debug.Log("AddScore called: +" + value);
        score += value;
        Debug.Log("Current score = " + score);
        OnScoreChanged?.Invoke(value, score);
    }

    public void TakeDamage(int dmg)
    {
        int oldHp = hp;
        hp = Mathf.Max(0, hp - dmg);
        OnHpChanged?.Invoke(hp, oldHp);

        Debug.Log("Player HP: " + hp);
        cameraShake?.Shake();
        Debug.Log("TakeDamage called");
        FindAnyObjectByType<DamageOverlayUI>()?.Flash();
                AudioManager.Instance.PlaySFX(AudioManager.Instance.damage);


        if (hp == 0)
        {
        FindAnyObjectByType<GameOverUI>()?.ShowGameOver();
                AudioManager.Instance.PlaySFX(AudioManager.Instance.gameOver);

        }
    }
    
}
public enum TasteType
{
    Sweet,
    Salty,
    Sour,
    Bitter,
    Umami
}
