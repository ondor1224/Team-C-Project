using System.Collections;
using Codice.CM.Common;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Jain
{
    public class Player : MonoBehaviour
    {
        public float hp;
        public float maxHp;
        public float damage;
        public float speed;
        public float stun = 3f;
        public static bool Q = false;
        public static bool Z = false;
        public static bool E = false;
        public static bool X = false;

        public GameObject playerRadius;

        //컴포넌트
        Store store;
        Animator anim;

        //적의 범위에 들어왔나?
        public bool radiusCheck;

        void Start()
        {
            anim = GetComponent<Animator>();
            store = GameObject.Find("Shop").GetComponent<Store>();
            if (store.Upgradeleveal[1] != 0)
            {
                damage = damage * (store.Upgradeleveal[1] * 1.5f);
            }
            if (store.Upgradeleveal[2] != 0)
            {
                hp = hp * (store.Upgradeleveal[2] * 3f);
                maxHp = hp;
            }

            ApplyShopStats();
        }

        public void ApplyShopStats()
        {
            damage += INSore.saveAttackPower;
            maxHp += INSore.saveHp;
            hp += INSore.saveHp;
            speed += INSore.saveSpeed;
        }

        public static void ResetShopStats()
        {
            Q = false;
            Z = false;
            E = false;
            X = false;
        }

        public void Skill()
        {
            if(Input.GetKeyDown(KeyCode.Q) && INSore.HasSkillQ && !Q)
            {
                Q = true;
                SkillQ();
            }
            if (Input.GetKeyDown(KeyCode.Z) && INSore.HasSkillZ && !Z)
            {
                Z = true;
                SkillZ();
            }
            if (Input.GetKeyDown(KeyCode.E) && INSore.HasSkillE && !E)
            {
                E = true;
                StartCoroutine(SkillE());
            }
            if (Input.GetKeyDown(KeyCode.X) && INSore.HasSkillX && !X)
            {
                X = true;
                SkillX();
            }
        }

        public void SkillQ()
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            foreach (GameObject enemyObj in enemies)
            { 
                Destroy(enemyObj);
            }
        }
        public void SkillZ()
        {
            Player[] allies = FindObjectsOfType<Player>();
            foreach (Player ally in allies)
            {
                ally.hp = ally.maxHp;

            }
        }

        public IEnumerator SkillE()
        {
            Enemy[] enemies = FindObjectsOfType<Enemy>();
            float[] oldSpeed = new float[enemies.Length];

            for (int i = 0; i < enemies.Length; i++)
            {
                oldSpeed[i] = enemies[i].speed;
                enemies[i].speed = 0f;
            }

            yield return new WaitForSeconds(stun);
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i] != null)
                {
                    enemies[i].speed = oldSpeed[i];
                }
            }
        }

        public void SkillX()
        {
            GameManager gm = FindAnyObjectByType<GameManager>();
            if (gm != null && gm.bossCheck != 1)
            {
                gm.stageTime += 10f;
            }
        }


        public  void Update()
        {
            if (!radiusCheck)
            {
                Move();
            }
        }

        void Move()
        {
            //적을 이동시킴
            Vector3 moveVec = new Vector3(-1f, 0f, 0f) * speed * Time.deltaTime;
            transform.position += moveVec;
            anim.SetBool("Walk", moveVec != Vector3.zero);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "EnemyTower")
            {
                Debug.Log("EnemyTower에 닿아 소멸함");
                Destroy(gameObject);
            }
            if (other.name == "EnemyRadius")
            {
                Debug.Log("적의 범위 안에 들어왔음");
                CancelInvoke("Move");
                radiusCheck = true;
                anim.SetBool("Walk", false);
            }
            if (other.tag == "Bullet")
            {
                Bullet bullet = other.GetComponent<Bullet>();
                Destroy(other.gameObject);
                hp -= bullet.damage;

                Die();
            }
            if (other.tag == "Attack")
            {
                Attack attack = other.GetComponent<Attack>();
                hp -= attack.damage;
                Destroy(other.gameObject);

                Die();
            }
            if (other.tag == "Boss1Pattern")
            {
                Enemy enemy = GameObject.FindGameObjectWithTag("Boss").GetComponent<Enemy>();
                hp -= enemy.damage;

                Die();
            }
            if (other.tag == "Boss3Pattern2")
            {
                Debug.Log("안녕");
                Enemy enemy = GameObject.FindGameObjectWithTag("Boss").GetComponent<Enemy>();
                hp -= enemy.damage;

                Die();
            }
            if (other.tag == "Enemy")
            {
                Enemy enemy = other.GetComponent<Enemy>();
                hp -= enemy.damage;
                Debug.Log(hp);

                Die();
            }
        }

        void Die()
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

            foreach (GameObject obj in enemies)
            {
                Enemy enemy = obj.GetComponent<Enemy>();

                if (hp < 1f)
                {
                    Destroy(gameObject);
                    Destroy(playerRadius);
                    enemy.radiusCheck = false;
                    Debug.Log("플레이어가 삭제됨!");
                }
            }
        }
    }
}
