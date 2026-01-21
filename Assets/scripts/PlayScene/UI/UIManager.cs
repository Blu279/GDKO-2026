using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public PlayerStats playerStats;
    public TMP_Text hpText;

    void Start()
    {
        playerStats.OnHpChanged += UpdateHpUI;
        UpdateHpUI(playerStats.hp, playerStats.hp);
        //UpdateScoreUI()
    }

    void UpdateHpUI(int oldHp, int newHp)
{
    hpText.text = newHp.ToString();

}
}
