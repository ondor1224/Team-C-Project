using Jain;
using UnityEngine;
using UnityEngine.UI;

public class money : MonoBehaviour
{
   
    public Text moneyText;
    

    public void Update()
    {
        moneyText.text = $"{GameManager.money.ToString("N0")}¿ø";
    }

    
}
