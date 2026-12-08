using UnityEngine;
using TMPro;

public class SOUIintUpdate : MonoBehaviour
{
    public SOint soInt;
    public TextMeshProUGUI uiTextValue;
    void Start()
    {
        uiTextValue.text = soInt.value.ToString();
    }

   
    void Update()
    {
        uiTextValue.text = soInt.value.ToString();
    }
}
