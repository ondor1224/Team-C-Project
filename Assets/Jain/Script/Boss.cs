using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Jain
{
    public class Boss : MonoBehaviour
    {
        // 보스가 가지는 포지션
        public int position;

        //보스의 패턴 랜덤화
        int pattern;

        //공격 딜레이
        public float attackDelta;

        //해당 코루틴이 발동 중인지 감지함
        bool isDrotShot;
        bool isHeal;
        bool isAttack;
        bool isSummon;

        //공격 패턴
        public GameObject pattern1;
        public GameObject pattern2;

        //소환 대상
        public List<GameObject> miniBossList = new List<GameObject>();

        //컴포넌트
        Enemy enemy;
        GameManager gameManager;
        Animator anim;
        Rigidbody rb;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            enemy = GetComponent<Enemy>();
            anim = GetComponent<Animator>();
            gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
            position = gameManager.stage / 3;
            if (position == 1)
            {
                enemy.damage = 10f;
                enemy.hp = 250f;
                enemy.maxHp = enemy.hp;
                enemy.speed = 0.4f;
            }
            else if (position == 2)
            {
                enemy.damage = 20f;
                enemy.hp = 400f;
                enemy.maxHp = enemy.hp;
                enemy.speed = 0.9f;
            }
            else if (position == 3)
            {
                enemy.damage = 35f;
                enemy.hp = 370f;
                enemy.maxHp = enemy.hp;
                enemy.speed = 0.2f;
            }
            else if (position == 4)
            {
                enemy.damage = 25f;
                enemy.hp = 760f;
                enemy.maxHp = enemy.hp;
                enemy.speed = 0.6f;
            }
            else
            {
                enemy.damage = 50f;
                enemy.hp = 1000f;
                enemy.maxHp = enemy.hp;
                enemy.speed = 1.2f;
            }
        }

        void Update()
        {
            DeltaMin();
            if (enemy.radiusCheck)
            {
                if (attackDelta <= 0f)
                {
                    if (position == 1) Boss1Attack();
                    else if (position == 2) Boss2Attack();
                    else if (position == 3) Boss3Attack();
                    else if (position == 4) Boss4Attack();
                    else FinalBossAttack();
                }
            }
        }

        void DeltaMin()
        {
            if (attackDelta > 0f)
            {
                attackDelta -= Time.deltaTime;
            }
        }

        void Boss1Attack()
        {
            pattern = Random.Range(0, 2);
            if (pattern == 0)
            {
                if (!isDrotShot)
                {
                    StartCoroutine("DropShot");
                }
            }
            else
            {
                if (!isDrotShot)
                {
                    Swing();
                }
            }
        }

        void Boss2Attack()
        {
            pattern = Random.Range(0, 2);
            if (pattern == 0)
            {
                if (!isDrotShot)
                {
                    StartCoroutine("DropShot");
                }
            }
            else
            {
                if (!isDrotShot)
                {
                    Swing();
                }
            }
        }

        void Boss3Attack()
        {
            pattern = Random.Range(0, 2);
            if (pattern == 0)
            {
                if (!isAttack)
                {
                    if (!isHeal)
                    {
                        StartCoroutine("Heal");
                    }
                }
            }
            else
            {
                if (!isHeal)
                {
                    if (!isAttack)
                    {
                        StartCoroutine("Attack");
                    }
                }
            }
        }

        void Boss4Attack()
        {
            pattern = Random.Range(0, 2);
            if (pattern == 0)
            {
                if (!isHeal)
                {
                    if (!isDrotShot)
                    {
                        StartCoroutine("DropShot");
                    }
                }
            }
            else
            {
                if (!isDrotShot)
                {
                    if (!isHeal)
                    {
                        StartCoroutine("Heal");
                    }
                }
            }
        }

        void FinalBossAttack()
        {
            if (!isSummon)
            {
                StartCoroutine("Summon");
            }
        }

        IEnumerator Heal()
        {
            isHeal = true;
            float heal;
            if (position == 1)
            {
                heal = 50f;
            }
            else
            {
                heal = 75f;
            }
            anim.SetTrigger("Heal");
            if (enemy.hp / enemy.maxHp < 1f)
            {
                if (enemy.hp > enemy.maxHp - heal) enemy.hp += enemy.hp - (enemy.maxHp - heal);
                else enemy.hp += heal;
            }
            yield return new WaitForSeconds(0.5f);
            if (position == 1)
            {
                Instantiate(pattern1, transform.position + new Vector3(1.5f, 0f, -0.3f), pattern1.transform.rotation);
            }
            attackDelta = 5f;
            isHeal = false;
        }

        IEnumerator Attack()
        {
            //추가 작업 필요 - 오브젝트 생성 및 공격 매커니즘 미구현
            isAttack = true;
            anim.SetTrigger("Attack");
            yield return new WaitForSeconds(0.5f);
            Instantiate(pattern2, transform.position, pattern2.transform.rotation);
            attackDelta = 3.5f;
            isAttack = false;
        }

        IEnumerator DropShot()
        {
            isDrotShot = true;
            float jumpPower = 10f;
            rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
            yield return new WaitForSeconds(1.2f);
            anim.SetTrigger("DropShot");
            yield return new WaitForSeconds(0.95f);
            Instantiate(pattern1, transform.position + new Vector3(1.5f, -1.2f, 0f), pattern1.transform.rotation);
            yield return new WaitForSeconds(0.5f);
            attackDelta = 4.5f;
            isDrotShot = false;
        }

        void Swing()
        {
            anim.SetTrigger("Swing");
            Instantiate(pattern2, transform.position + new Vector3(2.8f, -1.2f, 0f), pattern2.transform.rotation);
            attackDelta = 2.5f;
        }
        
        IEnumerator Summon()
        {
            isSummon = true;
            anim.SetTrigger("Summon");
            yield return new WaitForSeconds(0.5f);
            GameObject miniBoss = miniBossList[Random.Range(0, 4)];
            Enemy miniBossStatus = miniBoss.GetComponent<Enemy>();
            miniBossStatus.hp = 1;
            Instantiate(miniBoss, transform.position + new Vector3(-2f, 0f, 0f), transform.rotation);
            attackDelta = 5.0f;
            isSummon = false;
        }

        private void OnDestroy()
        {
            if (gameManager.stage / 3 == 1)
            {
                gameManager.mapList[1].SetActive(false);
                gameManager.mapList[2].SetActive(true);
            }
            else if (gameManager.stage / 3 == 2)
            {
                gameManager.mapList[3].SetActive(false);
                gameManager.mapList[4].SetActive(true);
            }
            else if (gameManager.stage / 3 == 3)
            {
                gameManager.mapList[5].SetActive(false);
                gameManager.mapList[6].SetActive(true);
            }
            else if (gameManager.stage / 3 == 4)
            {
                gameManager.mapList[7].SetActive(false);
                gameManager.mapList[8].SetActive(true);
            }
            gameManager.bossCheck = 0;
            GameManager.money += 100;
            gameManager.stageTime = 0f;
            gameManager.stage += 1;
            if (position == 5)
            {
                gameManager.ResultsUI.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }
}
