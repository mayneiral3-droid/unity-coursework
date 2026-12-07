using UnityEngine;
using TMPro;  

public class MoneyUI : MonoBehaviour
{
    private TextMeshProUGUI textComponent;
    private PlayerMoney money;

    void Start()
    {
        textComponent = GetComponent<TextMeshProUGUI>();
        money = FindObjectOfType<PlayerMoney>();
    }

    void Update()
    {
        if (money != null && textComponent != null)
        {
            textComponent.text = "Деньги: " + money.GetMoney();
        }
    }
}