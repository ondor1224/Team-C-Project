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
    public GameObject[] Yesbuy = new GameObject[10];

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

    public void OnEnable()
    {
        RefreshYesbuyUI();
    }

    public bool IsPurchased(int index)
    {
        switch ((ShopItem)index)
        {
            case ShopItem.DiceCountUp: return diceCount > 1;
            case ShopItem.MaxCostUP: return saveMaxCost > 0;
            case ShopItem.KilAll: return HasSkillQ;
            case ShopItem.AttackUP: return saveAttackPower > 0;
            case ShopItem.FullHealSkill: return HasSkillZ;
            case ShopItem.SpeedUP: return saveSpeed > 0f;
            case ShopItem.MaxHpUp: return saveHp > 0;
            case ShopItem.StunAllSkill: return HasSkillE;
            case ShopItem.TimeReduceSkill: return HasSkillX;
            case ShopItem.CostRegenSpeedUp: return costRegnDelte < 1.5f;
            default: return false;
        }
    }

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
        if(Yesbuy[index] != null)
        {
            Yesbuy[index].SetActive(true);
        }
    }

    public void RefreshYesbuyUI()
    {
        for (int i = 0; i < Yesbuy.Length; i++)
        {
            if (Yesbuy[i] != null)
            {
                Yesbuy[i].SetActive(IsPurchased(i));
            }
        }
    }

    public void NotBeyX()
    { 
        Notbuy.SetActive(false);
    }


}
