using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.PlayerLoop;

[System.Serializable]
public class CustomizationData
{
    [field: SerializeField]
    public CustomizationType Type { get; private set; }

    [field: SerializeField]
    public positionedSprite Sprite { get; private set; }

    public CustomizationData(CustomizationType t, positionedSprite s)
    {
        Type = t; 
        Sprite = s;
    }
}