using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public void StartGameButton()
    {
        SceneManager.LoadScene("Game");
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
