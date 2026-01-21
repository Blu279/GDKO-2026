using UnityEngine;

public class PlayerTasteUI : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private PlayerStats player;

    [Header("Taste Items")]
    [SerializeField] private TasteItemUI sweetUI;
    [SerializeField] private TasteItemUI saltyUI;
    [SerializeField] private TasteItemUI sourUI;
    [SerializeField] private TasteItemUI bitterUI;
    [SerializeField] private TasteItemUI umamiUI;

    void Start()
    {
        player.LoadSavedTasteInfo();
        UpdateUI();
    }

    public void UpdateUI()
    {
        sweetUI.SetValue(player.sweet);
        saltyUI.SetValue(player.salty);
        sourUI.SetValue(player.sour);
        bitterUI.SetValue(player.bitter);
        umamiUI.SetValue(player.umami);
    }
}
