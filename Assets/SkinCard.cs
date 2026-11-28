using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkinCard : MonoBehaviour
{
    public int skinIndex;

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI priceText;
    public Button actionButton;
    public TextMeshProUGUI actionLabel;
    public SkinScreen screen;

    void Awake()
    {
        if (actionButton != null)
            actionButton.onClick.AddListener(OnActionClicked);
    }

    public void Refresh()
    {
        int i = skinIndex;
        bool unlocked = SkinData.IsUnlocked(i);
        bool selected = SkinData.SelectedSkin == i;

        if (nameText != null)
        {
            nameText.text = SkinData.Names[i];
            nameText.color = SkinData.Tints[i];
        }

        if (descriptionText != null)
            descriptionText.text = SkinData.Descriptions[i];

        if (priceText != null)
            priceText.text = unlocked ? "Owned" : SkinData.Prices[i] + " coins";

        if (actionButton == null || actionLabel == null) return;

        if (selected)
        {
            actionLabel.text = "Selected";
            actionButton.interactable = false;
        }
        else if (unlocked)
        {
            actionLabel.text = "Select";
            actionButton.interactable = true;
        }
        else
        {
            actionLabel.text = "Buy";
            actionButton.interactable = SkinData.CanAfford(i);
        }
    }

    void OnActionClicked()
    {
        if (SkinData.IsUnlocked(skinIndex))
            SkinData.Select(skinIndex);
        else if (SkinData.TryBuy(skinIndex))
            SkinData.Select(skinIndex); // select it right after buying

        if (screen != null) screen.RefreshAll();
        else Refresh();
    }
}