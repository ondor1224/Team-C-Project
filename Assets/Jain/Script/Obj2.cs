using UnityEngine;

public class Obj2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 2f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(-3f, 0f, 0f) * Time.deltaTime;
    }
}
