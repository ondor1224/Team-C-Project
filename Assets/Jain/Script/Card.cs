
using Jain;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    // 카드 설정
    public GameObject[] card;
    public int max = 3;

    // 재활용 시스템
    public List<int> Recycling = new List<int>();
    public List<int> atmosphere = new List<int>();
    public int recycleMax = 5;

    // 캐릭터 소환 설정
    [Header("대응 캐릭터 프리팹 설정")]
    public GameObject[] playerPrefabs;
    public Transform spawnPoint;

    // 가져올 주사위 숫자
    public int diceNum;

    // 가지고 있는 코스트
    public int cost;
    public int maxCost = 100;
    public Slider costSlider;

    // 해당 카드에 필요한 코스트
    public int askCost_Cord0;
    public int askCost_Cord1;
    public int askCost_Cord2;

    // 기다릴 시간
    float delta;

    // 컴포넌트
    Dice dice;
    Store store;

    // 오브젝트
    public Text costUI;

    public void Awake()
    {
        dice = GameObject.Find("Dice").GetComponent<Dice>();
    }

    public void Start()
    {
        store = GameObject.Find("Shop").GetComponent<Store>();
        store.gameObject.SetActive(false);

        ApplyShopStats();

        costSlider.maxValue = maxCost;
        costSlider.value = cost;
        costUI.text = $"{cost}/{maxCost}";

        foreach (int Num in M.Set)
        {
            if (!Recycling.Contains(Num) && !atmosphere.Contains(Num))
            {
                atmosphere.Add(Num);
            }
        }

        AddCard();
    }

    // 상점 강화 능력치 적용
    public void ApplyShopStats()
    {
        maxCost += INSore.saveMaxCost;
        delta = INSore.costRegnDelte;
    }

    // 카드 추가
    public void AddCard()
    {
        while (atmosphere.Count > 0 && GetActiveCardCount() < max)
        {
            int randomCardId = UnityEngine.Random.Range(0, atmosphere.Count);
            int nextCardId = atmosphere[randomCardId];

            atmosphere.RemoveAt(randomCardId);

            if (IsValidIndex(nextCardId) && !card[nextCardId].activeSelf)
            {
                card[nextCardId].SetActive(true);
            }
        }
    }

    // 활성화된 카드 개수 확인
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

    // 카드 선택
    public void SelectCard(int cardId, int requiredCost)
    {
        if (!IsValidIndex(cardId)) return;
        if (!card[cardId].activeSelf) return;
        if (!IsValidPrefabIndex(cardId)) return;
        if (cost < requiredCost) return;
        if (Recycling.Contains(cardId)) return;

        if (dice != null)
        {
            dice.RollDice();
        }

        cost -= requiredCost;
        ReloadUI();

        // 선택한 카드에 대응하는 캐릭터 소환
        SpawnCharacter(cardId);

        // 사용한 카드 비활성화
        card[cardId].SetActive(false);

        // 재활용 리스트에 추가
        Recycling.Add(cardId);

        // 재활용 카드가 최대 개수에 도달하면 복귀
        if (Recycling.Count >= recycleMax)
        {
            RestoreRecyclingCards();
        }

        // 새로운 카드 추가
        AddCard();
    }

    // 캐릭터 소환
    private void SpawnCharacter(int cardId)
    {
        if (!IsValidPrefabIndex(cardId)) return;

        Vector3 pos = spawnPoint != null
            ? spawnPoint.position
            : Vector3.zero;

        Quaternion rot = spawnPoint != null
            ? spawnPoint.rotation
            : Quaternion.identity;

        Instantiate(playerPrefabs[cardId], pos, rot);
    }

    // 재활용 카드 복귀
    private void RestoreRecyclingCards()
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

    // 카드 인덱스 검사
    private bool IsValidIndex(int index)
    {
        return card != null
            && index >= 0
            && index < card.Length
            && card[index] != null;
    }

    // 캐릭터 프리팹 인덱스 검사
    private bool IsValidPrefabIndex(int index)
    {
        return playerPrefabs != null
            && index >= 0
            && index < playerPrefabs.Length
            && playerPrefabs[index] != null;
    }

    // 카드 클릭
    public void cardClick(int cardId)
    {
        if (cardId == 0)
        {
            SelectCard(cardId, askCost_Cord0);
        }
        else if (cardId == 1)
        {
            SelectCard(cardId, askCost_Cord1);
        }
        else if (cardId == 2)
        {
            SelectCard(cardId, askCost_Cord2);
        }
    }
}
