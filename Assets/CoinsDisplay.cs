using UnityEngine;
using TMPro;

public class CoinsDisplay : MonoBehaviour
{
    public TextMeshProUGUI coinsText;
    public string prefix = "Coins: ";

    void Awake()
    {
        if (coinsText == null)
            coinsText = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (coinsText != null)
            coinsText.text = prefix + SkinData.TotalCoins;
    }
}