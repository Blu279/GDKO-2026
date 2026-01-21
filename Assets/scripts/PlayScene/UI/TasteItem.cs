using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TasteItem : MonoBehaviour
{
    [Header("UI")]
    public Image checkIcon; 
    public TMP_Text valueText;

    [Header("Taste Colors")]
    public Color sweetColor;
    public Color saltyColor;
    public Color sourColor;
    public Color bitterColor;
    public Color umamiColor;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color fadedColor = new Color(1, 1, 1, 1);

    public void Setup(
        TasteType type,
        int obstacleValue,
        int playerValue
    )
    {
        valueText.text = obstacleValue.ToString();

        bool pass = playerValue >= obstacleValue;

        // Tick
        //checkIcon.gameObject.SetActive(pass);

        // Color
        Color baseColor = GetTasteColor(type);
        valueText.color = baseColor;
        //valueText.color = pass ? baseColor * fadedColor : baseColor;
    }

    Color GetTasteColor(TasteType type)
    {
        return type switch
        {
            TasteType.Sweet  => sweetColor,
            TasteType.Salty  => saltyColor,
            TasteType.Sour   => sourColor,
            TasteType.Bitter => bitterColor,
            TasteType.Umami  => umamiColor,
            _ => Color.white
        };
    }
}
