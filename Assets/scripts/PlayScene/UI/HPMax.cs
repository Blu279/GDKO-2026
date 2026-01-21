using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using DG.Tweening;

public class HPMax : MonoBehaviour
{
    public PlayerStats player;
    public GameObject hpMaxIconPrefab;
    public Transform hpMaxContainer;

    public List<GameObject> MaxIcons = new();


    void OnEnable()
    {
        if (player == null)
            player = FindAnyObjectByType<PlayerStats>();
        Init(player.hp);
    }

    void OnDisable()
    {
        if (player == null) return;
    }

    void Init(int hp)
    {
        Clear();

        for (int i = 0; i < hp; i++)
            AddIcon();
    }
    
    void AddIcon()
    {
        var icon = Instantiate(hpMaxIconPrefab, hpMaxContainer);
        MaxIcons.Add(icon);
    }

    void Clear()
    {
        foreach (var i in MaxIcons)
        i.transform
        .DOScale(0, 0.25f)
        .SetEase(Ease.InBack)
        .OnComplete(() => Destroy(i));
        MaxIcons.Clear();
    }
}
