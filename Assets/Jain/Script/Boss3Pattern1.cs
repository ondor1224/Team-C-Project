using UnityEngine;

namespace Jain
{
    public class Boss3Pattern1 : MonoBehaviour
    {
        void Start()
        {
            Destroy(gameObject, 2f);
        }

        void Update()
        {
            transform.localScale += new Vector3(5f, 5f, 5f) * Time.deltaTime;
        }
    }
}
