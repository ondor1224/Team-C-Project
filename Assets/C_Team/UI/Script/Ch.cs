using UnityEngine;
using UnityEngine.UI;

public class Ch : MonoBehaviour
{
    
    public GameObject front;
    public GameObject back;

    public Animator anim;

    public Image frontImage;

    public void Exit()
    {
        if(gameObject.activeSelf == true)
        {
            gameObject.SetActive(false);
        }
    }

    
    public void OpenCard()
    {
        anim.SetBool("isOpen", true);
        front.SetActive(true);
        back.SetActive(false);

    }
}
