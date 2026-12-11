using Codice.CM.Common;
using UnityEngine;

public class PlayerRadius : MonoBehaviour
{
    public float speed;
    Vector3 moveVec;

    void Start()
    {
        
    }

    void Update()
    {
        moveVec = new Vector3(-1f, 0f, 0f) * speed * Time.deltaTime;
        transform.position += moveVec;
    }
}
