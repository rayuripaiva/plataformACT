using UnityEngine;
using Assets.Scripts.EBAC.Core;
using TMPro;
public class ItemManager : Singleton<ItemManager>
{
    public TextMeshProUGUI uiTextCoins;
    public SOint coins;



    private void Start()
    {
        Reset();
    }
    private void Reset()
    {
        coins.value = 0;
       
    }

    public void AddCoins(int amount = 1)
    {
        coins.value += amount;
        
    }

    
}
