using JetBrains.Annotations;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class sET : MonoBehaviour
{
    public GameObject[] card;
    public static List<int>Set = new List<int>();
    public void Start()
    {
        foreach(int Num in Gg.duplicateNum)
        {
            card [Num].SetActive(true);
        }
    }

    public void SetCard(int cardId)
    {
        if (Set.Count >= 10)
        {
            Debug.Log("배치가능한 아군이 다 차있습니다.");
        }
        else if(Set.Contains(cardId))
        {
            Set.Remove(cardId);
        }
        else if(Set.Count < 10)
        {
            Set.Add(cardId);
        }
      

    }
}
