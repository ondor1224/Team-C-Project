using Codice.CM.Client.Differences.Graphic;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Jain
{
    public class GameManager : MonoBehaviour
    {

        public Text moneyText;
        public Text stageText;
        public Text stageTimeText;
        public TMP_Text lastmoneyText;
        public TMP_Text laststageText;
        
        //생성 딜레이 시간
        public float delayTime;

        //몹 최대 생성 수
        public int enemyCount;

        //현재 스테이지
        public int stage;

        //현재 스테이지에서 머무른 시간
        public float stageTime;

        //보스가 현재 소환되어있는지 체크
        public int bossCheck;

        //플레이어가 가진 돈
        public static int money = 100;

        float time;

        //오브젝트
        public GameObject shop;
        public GameObject enemyTower;
        public GameObject[] enemy;
        public GameObject[] boss;
        public GameObject[] players;
        public GameObject playerTower;
        public GameObject bossTimeLine;
        public GameObject mainCamera;
        public GameObject bossName;
        public GameObject card;
        public GameObject rawImage;
        public GameObject UI1;
        public GameObject UI2;
        public GameObject UI3;
        public GameObject UI4;
        public GameObject UI5;
        public GameObject UI6;
        public GameObject ResultsUI;
        public TMP_Text bossTitle;

        //특정 색깔을 리스트화
        public List<TMP_ColorGradient> bossPreset = new List<TMP_ColorGradient>();
        public TextMeshProUGUI bossColor;

        //모든 몹을 리스트화
        public List<GameObject> enemyList = new List<GameObject>();

        //모든 맵을 리스트화
        public List<GameObject> mapList = new List<GameObject>();

        public void UpdateAllUI()
        {
            moneyText.text = $"{money.ToString("N0")}원";
            stageText.text = $"{stage}스테이지";
            stageTimeText.text = $"{stageTime.ToString("F2")}초";
            lastmoneyText.text = $"{money.ToString("N0")}원";
            laststageText.text = $"{stage}스테이지";

        }

        void Update()
        {
            time += Time.deltaTime;
            if (time > delayTime)
            {
                StartCoroutine(EnemySpawn());
                time = 0f;
            }
            //보스 스테이지를 제외한 스테이지에 머무른 시간을 체크하고 지정된 시간에 다다르면 스테이지 넘어가기
            if (bossCheck != 1)
            {
                if (stageTime >= 30f)
                {
                    foreach (GameObject obj in enemyList)
                    {
                        Destroy(obj);
                    }
                    enemyList.Clear();
                    stageTime = 0f;
                    stage += 1;
                    if (stage % 3 == 0)
                    {
                        money += 10;
                        shop.SetActive(true);
                        Time.timeScale = 0f;
                    }
                    else
                    {
                        money += 10;
                    }
                }
                else
                {
                    stageTime += Time.deltaTime;
                }
            }
            UpdateAllUI();
            Cheat();
        }

        void Cheat()
        {
            if (Input.GetKeyDown("K"))
            {
                stageTime = 30f;
            }
        }

        IEnumerator EnemySpawn()
        {
            yield return new WaitForSeconds(delayTime);
            {
                //보스 스테이지를 제외한 모든 스테이지에서 몹의 갯수가 정해진 갯수보다 작을때 실행
                if (enemyList.Count < enemyCount && stage % 3 != 0)
                {
                    GameObject enemyMob = enemy[stage / 3];
                    enemyList.Add(Instantiate(enemyMob, enemyTower.transform.position + new Vector3(2.6f, -2f, 0f), enemyMob.transform.rotation));
                    yield return new WaitForSeconds(delayTime);
                }
                //보스 스테이지에서 보스가 한번도 소환되지 않았으면 실행
                else if (stage % 3 == 0 && bossCheck == 0)
                {
                    bossCheck = 1;
                    int i = stage / 3;
                    GameObject bossMob = boss[i - 1];
                    if (i == 1)
                    {
                        mapList[0].SetActive(false);
                        mapList[1].SetActive(true);
                    }
                    else if (i == 2)
                    {
                        mapList[2].SetActive(false);
                        mapList[3].SetActive(true);
                    }
                    else if (i == 3)
                    {
                        mapList[4].SetActive(false);
                        mapList[5].SetActive(true);
                    }
                    else if (i == 4)
                    {
                        mapList[6].SetActive(false);
                        mapList[7].SetActive(true);
                    }
                    else if (i == 5)
                    {
                        mapList[8].SetActive(false);
                        mapList[9].SetActive(true);
                    }
                    Enemy bossEnemy = bossMob.GetComponent<Enemy>();
                    card.SetActive(false); 
                    rawImage.SetActive(false);
                    UI1.SetActive(false);
                    UI2.SetActive(false);
                    UI3.SetActive(false);
                    UI4.SetActive(false);
                    UI5.SetActive(false);
                    UI6.SetActive(false);
                    bossTimeLine.SetActive(true);
                    Instantiate(bossMob, enemyTower.transform.position + new Vector3(2.6f, 0f, 0f), bossMob.transform.rotation);
                    bossEnemy.BossCancell();
                    yield return new WaitForSeconds(delayTime);
                    yield return new WaitForSeconds(0.7f);
                    bossName.SetActive(true);
                    if (i == 1)
                    {
                        bossTitle.text = "철혈의 패왕 \"오크왕\"";
                        bossColor.colorGradientPreset = bossPreset[0];
                    }
                    else if (i == 2)
                    {
                        bossTitle.text = "굶주린 늑대 \"짐승왕\"";
                        bossColor.colorGradientPreset = bossPreset[1];
                    }
                    else if (i == 3)
                    {
                        bossTitle.text = "망자들의 왕 \"사령왕\"";
                        bossColor.colorGradientPreset = bossPreset[2];
                    }
                    else if (i == 4)
                    {
                        bossTitle.text = "마석의 수호자 \"골렘왕\"";
                        bossColor.colorGradientPreset = bossPreset[3];
                    }
                    else if (i == 5)
                    {
                        bossTitle.text = "마계의 주인 \"마왕\"";
                        bossColor.colorGradientPreset = bossPreset[4];
                    }
                    yield return new WaitForSeconds(2.8f); //3.5f
                    bossTimeLine.SetActive(false);
                    card.SetActive(true);
                    rawImage.SetActive(true);
                    UI1.SetActive(true);
                    UI2.SetActive(true);
                    UI3.SetActive(true);
                    UI4.SetActive(true);
                    UI5.SetActive(true);
                    UI6.SetActive(true);
                    bossName.SetActive(false);
                    mainCamera.transform.position = new Vector3(0f, 13.37f, 8.35f);
                    mainCamera.transform.rotation = Quaternion.Euler(new Vector3(50f, 180f, 0f));
                }
                //모든 조건을 충족하지 않을때 실행
                else
                {
                    for (int i = 0; i < enemyCount; i++)
                    {
                        if (enemyList[i] == null)
                        {
                            enemyList.RemoveAt(i);
                        }
                    }
                }
            }
        }
    }
}
