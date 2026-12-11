using Jain;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Card : MonoBehaviour
{
    //캐릭터 데이터 가져오면 캐릭터 카드에 띄우기
    public GameObject[] card;
    public int max = 3;
    public List<int> Recycling = new List<int>();
    public List<int> atmosphere = new List<int>();
    
    



    //가져올 주사위 숫자
    public int diceNum;

    //가지고 있는 코스트
    public int cost;
    public int maxCost = 100;
    public Slider costSlider;

    //해당 카드에 필요한 코스트
    public int askCost_Cord0;
    public int askCost_Cord1;
    public int askCost_Cord2;

    //기다릴 시간
    float delta;

    //컴포넌트
    Dice dice;
    Store store;

    //오브젝트
    public Text costUI;
    
  

    public void Awake()
    {
        dice = GameObject.Find("Dice").GetComponent<Dice>();
     
    }
    public void Start()
    {
        store = GameObject.Find("Shop").GetComponent<Store>();
        store.gameObject.SetActive(false);
        if (store.Upgradeleveal[2] != 0)
        {
            cost = cost * (store.Upgradeleveal[2] * 2);
        }
        costSlider.maxValue = maxCost;
        costSlider.value = cost;
        costUI.text = $"{cost}/{maxCost}";
        
        foreach (int Num in M.Set)
        {
           if (!Recycling.Contains(Num) && !atmosphere.Contains(Num))
            {
                atmosphere.Add(Num);
            }

            AddCard();
        }
        ApplyShopStats();


    }

    public void ApplyShopStats()
    {
        maxCost += INSore.saveMaxCost;
        delta = INSore.costRegnDelte;
    }

    public void AddCard()
    {
        while (atmosphere.Count > 0 && GetActiveCardCount() < max)
        {
            int randomCardId = UnityEngine.Random.Range(0, atmosphere.Count);
            int nextCardId = atmosphere[randomCardId];
            atmosphere.RemoveAt(randomCardId);
            if (card[nextCardId] != null)
            {
                card[nextCardId].SetActive(true);
            }
        }
    }

    public int GetActiveCardCount()
    {
        int count = 0;
        for (int i = 0; i < card.Length; i++)
        {
            if (card[i] != null && card[i].activeSelf)
            {
                count++;
            }
        }
        return count;
        }

     public void Update()
     {
        costSlider.maxValue = maxCost;
        costSlider.value = cost;
        costUI.text = $"{cost}/{maxCost}";
        deltaMin();
        if (cost < 10)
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

        costUI.text = $"{cost}/{maxCost}";
        costSlider.value = cost;
        costSlider.maxValue = maxCost;
    }


    public void SelectCard(int cardId, int requiredCost)
    {
        if (cost >= requiredCost)
        {
            dice.RollDice();
            cost -= requiredCost;
            ReloadUI();
            card[cardId].SetActive(false);
            Recycling.Add(cardId);
            AddCard();

        }

        if (Recycling.Count >= max)
        {
            foreach (int id in Recycling)
            {
                if (!atmosphere.Contains(id))
                {
                    atmosphere.Add(id);
                }
            }
            Recycling.Clear();
        }
    }

    public void cardClick(int cardId)
    {
        if(cardId == 0)
        {
            SelectCard(cardId, askCost_Cord0);
        }
        else if(cardId == 1)
        {
            SelectCard(cardId, askCost_Cord1);
        }
        else if(cardId == 2)
        {
            SelectCard(cardId, askCost_Cord2);
        }
    }
}
