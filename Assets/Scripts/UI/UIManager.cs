using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [SerializeField]
    Slider playerslide;
    [SerializeField]
    TMP_Text cointtext;

    private void Awake()
    {
        instance = this;
    }

    public void updateslider(int currentvalue,int maxvalue)
    {
        playerslide.value = currentvalue;
        playerslide.maxValue = maxvalue;
    }

    public void updatecoin()
    {
        cointtext.text =  GameManager.instance.collectedcoin.ToString();
    }
}
