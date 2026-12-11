using Jain;
using UnityEngine;
using TMPro;
using log4net.Appender;

public class Store : MonoBehaviour
{
    //Upgradeleveal[0] = 최대 코스트 강화
    //Upgradeleveal[1] = 공격력 강화
    //Upgradeleveal[2] = 체력 강화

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
    //임시 지정 값
    public int saveAttackPowerUpgradeLevel;
    public int saveHpUpgradeLevel;
    public Card card;




    public GameManager gameManager;
    public TMP_Text[] UpgradeTexts;
    public GameObject[] ClickOn;

    public void Start()
    {
        UpdateUpgradeTexts();
        CheckClickOn();
    }

    public void ClickCard(int index)
    {
        if (Click == index)
        {
            Upgradeleveal[index]--;
            Click = -1;
            ClickOn[index].SetActive(false);
        }
        else if (Click == -1 && Upgradeleveal[index] < MaxUpgradeLevel)
        {
            Upgradeleveal[index]++;
            Click = index;
            ClickOn[index].SetActive(true);
        }

        UpdateUpgradeTexts();
    }

    public void UpdateUpgradeTexts()
    {
        for (int i = 0; i < UpgradeTexts.Length; i++)
        {
            UpgradeTexts[i].text = $"단계: {Upgradeleveal[i]} / {MaxUpgradeLevel}";
        }
    }

    public void SaveMenu()
    {
        if (Click == 0 && card != null)
        {
            card.maxCost += costBonusPerLevel;
            
        }
        if (Click == 1 && card != null)
        {
            saveAttackPowerUpgradeLevel += AttackPowerBonusPerLevel;
        }
        if (Click == 2 && card != null)
        {
            saveHpUpgradeLevel += hpBonusPerLevel;
        }

        Click = -1;
        CheckClickOn();
    }

    public void CheckClickOn()
    {
        for(int i = 0; i < ClickOn.Length; i++)
        {
            ClickOn[i].SetActive(false);
        }
    }

}
