using UnityEngine;
using UnityEngine.UI;

public class money : MonoBehaviour
{
    public int moneyInt = 0;
    public Text moneyText;

    public void Update()
    {
        moneyText.text = moneyInt.ToString();
    }

    
}
