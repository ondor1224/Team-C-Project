using Jain;
using UnityEngine;
using TMPro;

public class Store : MonoBehaviour
{
    public enum menu
    {
        MaxCostUpgrade,
        AttackPowerUpgrade,
        MaxHpUpgrade,

    }

    public menu[] menuType = new menu[3]
    {
        menu.MaxCostUpgrade,
        menu.AttackPowerUpgrade,
        menu.MaxHpUpgrade
    };
    public int[] Upgradeleveal = new int[3];
    public int Click = -1;
    public int MaxUpgradeLevel = 3;
    public int costBonusPerLevel = 25;
    public int hpBonusPerLevel = 10;
    public int AttackPowerBonusPerLevel = 10;

    

    public GameManager gameManager;
    public TMP_Text[] UpgradeTexts;

    public void ClickCard(int index)
    {
        if (Click == index)
        {
            Upgradeleveal[index]--;
            Click = -1;
        }
        else
        {
            Upgradeleveal[index]++;
            Click = index;
        }

        for (int i = 0; i < Upgradeleveal.Length; i++)
        {
            if (UpgradeTexts[i] != null)
            {
                UpgradeTexts[i].text = $"´Ü°è: {Upgradeleveal[i]}";
            }

        }
    }

}
