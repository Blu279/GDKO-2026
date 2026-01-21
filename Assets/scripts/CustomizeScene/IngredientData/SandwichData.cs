using UnityEngine;

[CreateAssetMenu(fileName = "SandwichData", menuName = "Scriptable Objects/SandwichData")]
public class SandwichData : ScriptableObject
{
    public int sweet;
    public int salty;
    public int sour;
    public int bitter;
    public int umami;

    public void Clear()
    {
        sweet = salty = sour = bitter = umami = 0;
    }
}
