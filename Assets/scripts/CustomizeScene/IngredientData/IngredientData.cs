using System;
using UnityEngine;

[Serializable]
public class Ingredient
{
    public string spriteID;
    public string category;
    public string spriteName;
    public int sweet;
    public int salty;
    public int sour;
    public int bitter;
    public int umami;
    public string tags;
}

[Serializable]
public class IngredientListWrapper
{
    public Ingredient[] ingredients;
}