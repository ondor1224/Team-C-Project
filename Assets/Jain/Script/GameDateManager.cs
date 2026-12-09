using System.Data.SqlTypes;
using UnityEngine;

public class GameDateManager : MonoBehaviour
{
    public static GameDateManager instance;
    public int money;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        instance = this;
        LoadDate();
    }

    void Update()
    {
        
    }

    public void LoadDate()
    {
        money = PlayerPrefs.GetInt("Money");
    }

    public void SaveDate()
    {
        PlayerPrefs.SetInt("Money", money);
        PlayerPrefs.Save();
    }
}