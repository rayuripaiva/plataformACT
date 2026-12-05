using UnityEngine;
using Assets.Scripts.EBAC.Core;
using TMPro;

public class UIinGameManager : Singleton<UIinGameManager>
{
    public TextMeshProUGUI uiTextCoins;

    public static void UpdateTextCoins(string s)
    {
        Instance.uiTextCoins.text = s;

    }
}
