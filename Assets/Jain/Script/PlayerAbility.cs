using Jain;
using UnityEditor;
using UnityEngine;

public class PlayerAbility : MonoBehaviour
{
    public int position;

    Animator anim;

    float attackDelta;

    public GameObject obj1;
    public GameObject obj2;
    public GameObject obj3;

    void Start()
    {
        
    }

    void Update()
    {
        DeltaMin();
        if (attackDelta <= 0f)
        {
            Hit();
            Throw();
            Shield();
            Support();
        }
    }

    void DeltaMin()
    {
        if (attackDelta > 0f)
        {
            attackDelta -= Time.deltaTime;
        }
    }

    void Hit()
    {
        if (position == 0)
        {
            Instantiate(obj1, transform.position + new Vector3(-2f, 0f, 0f), transform.rotation);
        }
    }

    void Throw()
    {
        if (position == 1)
        {
            Instantiate(obj2, transform.position + new Vector3(-2f, 0f, 0f), transform.rotation);
        }
    }

    void Shield()
    {
        if (position == 2)
        {
            Instantiate(obj3, transform.position + new Vector3(-2f, 0f, 0f), transform.rotation);
        }
    }

    void Support()
    {
        if (position == 3)
        {
            GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

            foreach (GameObject obj in players)
            {
                Player player = obj.GetComponent<Player>();
                if (player.hp / player.maxHp < 1f)
                {
                    if (player.hp > player.maxHp - 50f) player.hp += player.hp - (player.maxHp - 50f);
                    else player.hp += 50f;
                }
            }
        }
    }
}