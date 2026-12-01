using UnityEngine;
using TMPro;

public class MoneyDisplay : MonoBehaviour
{
    //how much money the player needs
    [SerializeField] private int moneyGoal = 10000;
    //text that shows the total
    [SerializeField] private TMP_Text moneyText;

    void Update()
    {
        moneyText.text = Stealable.totalMoney + "/" + moneyGoal + "$";
    }
}