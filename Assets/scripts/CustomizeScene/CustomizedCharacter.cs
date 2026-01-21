using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class CustomizedCharacter : ScriptableObject
{
    [field: SerializeField]
    public List<CustomizationData> Datas { get; private set; }

}