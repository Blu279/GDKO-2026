using System;
using UnityEngine;

[Serializable]
public class positionedSprite
{
    [field: SerializeField]
    public Sprite Sprite { get; private set; }
    [field: SerializeField]
    public Vector3 positionModifier { get; set; }
    [field: SerializeField]
    public string spriteName { get; private set; }
    
}