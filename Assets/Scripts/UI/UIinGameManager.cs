
using UnityEngine;
using Assets.Scripts.EBAC.Core;
using TMPro;

public class UIinGameManager : Singleton<UIinGameManager>
{
    public TextMeshProUGUI uiTextCoins;
    public TextMeshProUGUI uiTextLife;

    public static void UpdateTextCoins(string s)
    {
        if (Instance.uiTextCoins != null)
            Instance.uiTextCoins.text = s;
    }

    public static void UpdateTextLife(string s)
    {
        if (Instance.uiTextLife != null)
            Instance.uiTextLife.text = s;
    }
}
