using Jain;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    //캐릭터 데이터 가져오면 캐릭터 카드에 띄우기

    //가져올 주사위 숫자
    public int diceNum;

    //가지고 있는 코스트
    public int cost;

    //해당 카드에 필요한 코스트
    public int askCost_Cord0;
    public int askCost_Cord1;
    public int askCost_Cord2;

    //기다릴 시간
    float delta;

    //컴포넌트
    Dice dice;

    //오브젝트
    public Text costUI;

    void Start()
    {
        dice = GameObject.Find("Dice").GetComponent<Dice>();
    }

    void Update()
    {
        deltaMin();
        if (cost <= 10)
        {
            if (delta <= 0f)
            {
                cost += 1;
                delta = 1.5f;
                ReloadUI();
            }
        }
    }

    void deltaMin()
    {
        if (delta > 0f)
        {
            delta -= Time.deltaTime;
        }
    }

    void ReloadUI()
    {
        costUI.text = cost.ToString();
    }

    public void Card0()
    {
        if (cost >= askCost_Cord0)
        {
            dice.RollDice();
            cost -= askCost_Cord0;
            ReloadUI();
        }
    }

    public void Card1()
    {
        if (cost >= askCost_Cord1)
        {
            dice.RollDice();
            cost -= askCost_Cord1;
            ReloadUI();
        }
    }

    public void Card2()
    {
        if (cost >= askCost_Cord2)
        {
            dice.RollDice();
            cost -= askCost_Cord2;
            ReloadUI();
        }
    }
}
