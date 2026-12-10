using UnityEngine;
using TMPro;
using PlasticGui;
using Jain;

public class INSore : MonoBehaviour
{
    public enum ShopItem
    {
        DiceCountUp,
        MaxCostUP,
        KilAll,
        AttackUP,
        FullHealSkill,
        SpeedUP,
        MaxHpUp,
        StunAllSkill,
        TimeReduceSkill,
        CostRegenSpeedUp
    }

    public int price;
    public GameObject Notbuy;

    public static int diceCount = 1;
    public static int saveMaxCost;
    public static int saveAttackPower;
    public static int saveHp;
    public static float saveSpeed; 
    public static float costRegnDelte = 1.5f;

    public static bool HasSkillQ;
    public static bool HasSkillZ;
    public static bool HasSkillE;
    public static bool HasSkillX;

    public void Buy(int index)
    {
        if (GameManager.money < price)
        {
            Notbuy.SetActive(true);
            return;

        }
        GameManager.money -= price;
        switch ((ShopItem)index)
        {
            case ShopItem.DiceCountUp: diceCount = Mathf.Min(2, diceCount + 1); break;
            case ShopItem.MaxCostUP: saveMaxCost += 25; break;
            case ShopItem.KilAll: HasSkillQ = true; break;
            case ShopItem.AttackUP: saveAttackPower += 10; break;
            case ShopItem.FullHealSkill: HasSkillZ = true; break;
            case ShopItem.SpeedUP: saveSpeed += 1f; break;
            case ShopItem.MaxHpUp: saveHp += 10; break;
            case ShopItem.StunAllSkill: HasSkillE = true; break;
            case ShopItem.TimeReduceSkill: HasSkillX = true; break;
            case ShopItem.CostRegenSpeedUp: costRegnDelte = Mathf.Max(0.3f, costRegnDelte - 0.2f); break;
        }
    }

    public void NotBeyX()
    { 
        Notbuy.SetActive(false);
    }


}
