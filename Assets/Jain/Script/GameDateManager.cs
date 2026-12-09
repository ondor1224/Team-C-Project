using UnityEngine;

public class GameDateManager : MonoBehaviour
{
    public static GameDateManager instance;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        instance = this;
    }

    void Update()
    {
        
    }
}
