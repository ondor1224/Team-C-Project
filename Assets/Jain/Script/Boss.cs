using System.Collections;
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

        //공격 패턴
        public GameObject pattern1;
        public GameObject pattern2;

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
                enemy.speed = 0.4f;
            }
            else if (position == 2)
            {
                enemy.damage = 20f;
                enemy.speed = 0.9f;
            }
            else if (position == 3)
            {
                enemy.damage = 35f;
                enemy.speed = 0.2f;
            }
            else if (position == 4)
            {
                enemy.damage = 25f;
                enemy.speed = 0.6f;
            }
            else
            {
                enemy.damage = 50f;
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

        }
        void Boss4Attack()
        {

        }

        void FinalBossAttack()
        {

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
            Instantiate(pattern2, transform.position + new Vector3(2.8f, -0.4f, 0f), pattern2.transform.rotation);
            attackDelta = 2.5f;
        }

        private void OnDestroy()
        {
            gameManager.bossCheck = 0;
            gameManager.money += 100;
            gameManager.stageTime = 0f;
            gameManager.stage += 1;
        }
    }
}
