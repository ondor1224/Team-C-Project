using System.Collections.Generic;
using UnityEngine;

public class sET : MonoBehaviour
{
    public GameObject[] card;
    public GameObject[] click;
    public static List<int>Set = new List<int>();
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

    public void SetCard(int cardId)
    {
        if (Set.Contains(cardId))
        {
            Set.Remove(cardId);
            click[cardId].SetActive(false);
        }

        else if (Set.Count >= 10)
        {
            Debug.Log("배치가능한 아군이 다 차있습니다.");
        }
       
        else if(Set.Count < 10)
        {
            
            Set.Add(cardId);
            click[cardId].SetActive(true);
        }
      

    }
}
