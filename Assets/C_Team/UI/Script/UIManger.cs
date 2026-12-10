using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public GameObject NotSatrt;
    
    public void Awake()
    {
        NotSatrt = GameObject.Find("Canvas").transform.Find("NotStart").gameObject;
    }

    public void StartGameButton()
    {
        if (M.Set.Count < 10)
        {
            NotSatrt.SetActive(true);
            
        }
        else
        {
            SceneManager.LoadScene("Game");
        }
           

    }

    public void X()
    {
        NotSatrt.SetActive(false);
    }

    public void RoomGameButton()
    {
        SceneManager.LoadScene("Room");
    }

    public void TitleButton()
    {
        SceneManager.LoadScene("Start");
    }

    public void GachaGameButton()
    {
        SceneManager.LoadScene("Gacha");
    }

    public void StoreGameButton()
    {
        SceneManager.LoadScene("Store");
    }

    public void SetGameButton()
    {
        SceneManager.LoadScene("Set");
    }

    public void ExitGameButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
    
#endif

    }
}
