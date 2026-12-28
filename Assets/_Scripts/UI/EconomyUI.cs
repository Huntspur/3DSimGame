using UnityEngine;
using TMPro;

public class EconomyUI : MonoBehaviour
{
    [SerializeField]
    private EconomyManager economyManager;
    [SerializeField]
    private TMP_Text moneyText;
    [SerializeField]
    private TMP_Text powerText;

    private void OnEnable()
    {
        economyManager.OnMoneyChanged += UpdateMoney;
        economyManager.OnPowerChanged += UpdatePower;
    }

    private void OnDisable()
    {
        economyManager.OnMoneyChanged -= UpdateMoney;
        economyManager.OnPowerChanged -= UpdatePower;
    }

    private void UpdateMoney(int money)
    {
        moneyText.text = $"Money: {money}";
    }

    private void UpdatePower(int currentPower, int maxPower)
    {
        powerText.text = $"Power: {currentPower}/{maxPower}";
    }
}
