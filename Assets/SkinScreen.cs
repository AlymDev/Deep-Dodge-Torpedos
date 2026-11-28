using UnityEngine;
using TMPro;

public class SkinScreen : MonoBehaviour
{
    public GameObject skinsPanel;
    public TextMeshProUGUI coinsText;
    public CoinsDisplay menuCoins; // optional: the Coins text on the main menu
    public SkinCard[] cards;

    void Start()
    {
        if (skinsPanel != null)
            skinsPanel.SetActive(false);
    }

    public void Open()
    {
        if (skinsPanel != null)
            skinsPanel.SetActive(true);
        RefreshAll();
    }

    public void Close()
    {
        if (skinsPanel != null)
            skinsPanel.SetActive(false);
        if (menuCoins != null)
            menuCoins.Refresh();
    }

    public void RefreshAll()
    {
        if (coinsText != null)
            coinsText.text = "Coins: " + SkinData.TotalCoins;

        foreach (SkinCard card in cards)
        {
            if (card != null) card.Refresh();
        }
    }
}