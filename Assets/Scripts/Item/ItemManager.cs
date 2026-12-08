using UnityEngine;
using Assets.Scripts.EBAC.Core;

public class ItemManager : Singleton<ItemManager>
{
    public SOint coins;
    public SOint life;

    
    public int initialLife = 3;

    private void Start()
    {
        Reset();
    }

    private void Reset()
    {
        coins.value = 0;
        life.value = initialLife;
        UpdateUI();
    }

    public void AddCoins(int amount = 1)
    {
        coins.value += amount;
        UpdateUI();
    }

    public void AddLife(int amount = 1)
    {
        life.value += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        UIinGameManager.UpdateTextCoins(coins.value.ToString());
        UIinGameManager.UpdateTextLife(life.value.ToString());
    }
}
