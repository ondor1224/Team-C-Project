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
        public int damage;
        public float speed;

        public GameObject playerRadius;

        //ÄÄÆ÷³ÍÆ®
        Store store;

        void Start()
        {
            store = GameObject.Find("Shop").GetComponent<Store>();
            if (store.Upgradeleveal[1] != -1)
            {
                damage = damage * (store.Upgradeleveal[1] + 2);
            }
            if (store.Upgradeleveal[2] != -1)
            {
                hp = hp * (store.Upgradeleveal[2] + 2);
                maxHp = hp;
            }
        }

        void Update()
        {
            Move();
        }

        void Move()
        {
            //ÀûÀ» ÀÌµ¿½ÃÅ´
            Vector3 moveVec = new Vector3(-1f, 0f, 0f) * speed * Time.deltaTime;
            transform.position += moveVec;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "EnemyTower")
            {
                Debug.Log("EnemyTower¿¡ ´ê¾Æ ¼Ò¸êÇÔ");
                Destroy(gameObject);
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
                Debug.Log("¾È³ç");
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
                    Debug.Log("ÀÓ½Ã ÇÃ·¹ÀÌ¾î°¡ »èÁ¦µÊ!");
                }
            }
        }
    }
}
