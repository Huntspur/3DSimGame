using System;
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    //This script manages the player's economy, including money and power. It provides methods for purchasing objects, refunding costs, and upgrading the power limit. It also raises events when money or power changes, allowing other parts of the game to respond accordingly.

    [SerializeField]
    private int startingMoney = 1000;
    [SerializeField]
    private int maxPower = 100;

    [SerializeField, Range(0,1)]
    private float refundPercentage = 0.5f;

    public int Money { get; private set; }  // Current amount of money the player has
    public int CurrentPower { get; private set; }  // Current amount of power the player has
    public int MaxPower => maxPower;  // Maximum amount of power the player can have    

    public event Action<int> OnMoneyChanged;  //its a event becuase we want to notify other parts of the game when the money changes
    public event Action<int, int> OnPowerChanged; //current, max  

    private void Awake()
    {
        Money = startingMoney;
    }

    private void Start()
    {
        OnMoneyChanged?.Invoke(Money);
        OnPowerChanged?.Invoke(CurrentPower, MaxPower);    
    }

    private int powerCost(ObjectData data) => data.IsMachine ? data.PowerUsage : 0;

    public bool CanPlace(ObjectData data)
    {
        return Money >= data.Cost && CurrentPower + powerCost(data) <= MaxPower;
    }

    public bool AttemptPurchase(ObjectData data)
    {
        if (!CanPlace(data)) return false; //guard clause, if we cant place it we return false, how fancy

        Money -= data.Cost;
        CurrentPower += powerCost(data);
        OnMoneyChanged?.Invoke(Money);
        OnPowerChanged?.Invoke(CurrentPower, MaxPower);
        return true;
    }

    public void Refund(ObjectData data)
    {
        Money += (int)(data.Cost * refundPercentage);
        CurrentPower -= powerCost(data);
        OnMoneyChanged?.Invoke(Money);
        OnPowerChanged?.Invoke(CurrentPower, MaxPower);
    }

    public void GiveMoney(int amount)
    {
        Money += amount;
        OnMoneyChanged?.Invoke(Money);
    }

    public void UpgradePowerLimit(int amount)
    {
        maxPower += amount;
        OnPowerChanged?.Invoke(CurrentPower, MaxPower);
    }
}
