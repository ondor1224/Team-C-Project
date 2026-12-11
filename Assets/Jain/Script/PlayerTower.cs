using UnityEngine;

public class PlayerTower : MonoBehaviour
{
    public float hp;

    public GameObject ResultsUI;

    void Start()
    {

    }

    void Update()
    {
        
    }

    private void OnDestroy()
    {
        ResultsUI.SetActive(true);
        Time.timeScale = 0f;
    }
}