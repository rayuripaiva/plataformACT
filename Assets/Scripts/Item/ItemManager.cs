using UnityEngine;
using Assets.Scripts.EBAC.Core;
using TMPro;
public class ItemManager : Singleton<ItemManager>
{
    public TextMeshProUGUI uiTextCoins;
    public int coins;



    private void Start()
    {
        Reset();
    }
    private void Reset()
    {
        coins = 0;
        UpdateUI();
    }

    public void AddCoins(int amount = 1)
    {
        coins += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        UIinGameManager.UpdateTextCoins(coins.ToString());
    }
}
