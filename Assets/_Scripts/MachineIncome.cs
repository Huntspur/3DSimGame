using UnityEngine;

public class MachineIncome : MonoBehaviour
{
    private EconomyManager economyManager;

    [SerializeField]
    private int cashReward;
    [SerializeField]
    private float timer;
    private float interval;

    private bool isInitialised = false;

    public void Initialise(EconomyManager manager, int reward, float timeBetween) 
    {
        if (timeBetween <= 0) 
        {
            return;
        }

        interval = timeBetween;
        cashReward = reward;
        timer = timeBetween;
        economyManager = manager;
        isInitialised = true;
    }
   
    void Update()
    {
        if(!isInitialised)   
        {
            return;
        }

        timer -= Time.deltaTime;

        if (timer < 0)
        {
            economyManager.GiveMoney(cashReward);
            timer += interval;
        }
    }
}
