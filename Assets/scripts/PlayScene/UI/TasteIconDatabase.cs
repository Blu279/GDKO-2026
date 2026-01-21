using System.Collections.Generic;
using UnityEngine;

public class TasteIconDatabase : MonoBehaviour
{
    public static TasteIconDatabase Instance;

    public List<TasteIconPair> icons;

    private Dictionary<TasteType, Sprite> map;

    void Awake()
    {
        Instance = this;
        map = new Dictionary<TasteType, Sprite>();
        foreach (var p in icons)
            map[p.type] = p.icon;
    }

    public Sprite GetIcon(TasteType type)
    {
        return map[type];
    }
}

[System.Serializable]
public class TasteIconPair
{
    public TasteType type;
    public Sprite icon;
}
