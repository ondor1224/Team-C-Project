using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class Sete : MonoBehaviour
{
    public GameObject[] card;
    public GameObject[] click;
    public GameObject AllSet;
    public static List<int> Set => M.Set;
    public void Start()
    {
        foreach (int Num in Gg.duplicateNum)
        {
            card[Num].SetActive(true);
            click[Num].SetActive(false);
        }

        foreach (int clickId in Set)
        {
            if (click [clickId] != null)
            {
                click[clickId].SetActive(true);
            }
        }
    }

    public void Awake()
    {
        AllSet = GameObject.Find("Canvas").transform.Find("AllSet").gameObject;
    }

    public void SetCard(int cardId)
    {
        if (Set.Contains(cardId))
        {
            Set.Remove(cardId);
            click[cardId].SetActive(false);
        }

        else if (Set.Count >= 10)
        {
            AllSet.SetActive(true);
        }
       
        else if(Set.Count < 10)
        {
            Set.Add(cardId);
            click[cardId].SetActive(true);
        }
    }
}