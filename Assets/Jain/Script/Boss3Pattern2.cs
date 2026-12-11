using Codice.CM.Client.Differences;
using UnityEngine;

public class Boss3Pattern2 : MonoBehaviour
{

    void Start()
    {
        Destroy(gameObject, 2f);
    }

    void Update()
    {
        Event();
    }

    private void Event()
    {
        transform.localScale += new Vector3(1f, 1f, 1f) * Time.deltaTime;
    }
}
