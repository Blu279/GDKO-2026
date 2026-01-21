using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;

public class HPIconUI : MonoBehaviour
{
    public PlayerStats player;
    public GameObject hpIconPrefab;
    public Transform container;

    public List<GameObject> icons = new();


    void OnEnable()
    {
        if (player == null)
            player = FindAnyObjectByType<PlayerStats>();

        player.OnHpChanged += OnHpChanged;
        Init(player.hp);
    }

    void OnDisable()
    {
        if (player == null) return;
        player.OnHpChanged -= OnHpChanged;
    }

    void Init(int hp)
    {
        Clear();

        for (int i = 0; i < hp; i++)
            AddIcon();
    }

    void OnHpChanged(int newHp, int oldHp)
    {
        int hp = player.hp;
        int delta = newHp - oldHp;
        Debug.Log($"HP changed: {oldHp} -> {newHp}, delta = {delta}");

        if (delta < 0)
        {
            for (int i = 0; i < -delta; i++)
                RemoveIcon();
        }
        else if (delta > 0)
        {
            for (int i = 0; i < delta; i++)
                AddIcon();
        }
    }

    void AddIcon()
    {
        var icon = Instantiate(hpIconPrefab, container);
        icons.Add(icon);
    }

    void RemoveIcon()
    {
        if (icons.Count == 0) return;

        var icon = icons[^1]; // icon cuối
        icons.RemoveAt(icons.Count - 1);

        Destroy(icon);
    }

    void Clear()
    {
        foreach (var i in icons)
        i.transform
        .DOScale(0, 0.25f)
        .SetEase(Ease.InBack)
        .OnComplete(() => Destroy(i));
        icons.Clear();
    }
}
