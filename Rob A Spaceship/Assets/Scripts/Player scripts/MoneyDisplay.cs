using UnityEngine;
using TMPro;

public class MoneyDisplay : MonoBehaviour
{
    //how much money the player needs
    [SerializeField] private int moneyGoal = 10000;
    //text that shows the total
    [SerializeField] private TMP_Text moneyText;
    //Makes the goal amount of money see-able by the other scripts so I can use it for the escape pod script
    public static int MoneyGoal;

    void Awake()
    {
        MoneyGoal = moneyGoal;
        Stealable.totalMoney = 0;
    }

    void Update()
    {
        moneyText.text = Stealable.totalMoney + "/" + moneyGoal + "$";
    }
}