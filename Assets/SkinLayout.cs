using UnityEngine;
using TMPro;

// Positions the skins panel with anchors, so it fits any screen size.
// Runs when the scene starts. Attach it to SkinManager.
public class SkinLayout : MonoBehaviour
{
    void Awake()
    {
        SkinScreen screen = GetComponent<SkinScreen>();
        if (screen == null) return;

        // Coins text at the top
        if (screen.coinsText != null)
        {
            Place(screen.coinsText.rectTransform, 0.1f, 0.88f, 0.9f, 0.98f);
            Style(screen.coinsText, TextAlignmentOptions.Center);
        }

        // Back button at the bottom
        if (screen.skinsPanel != null)
        {
            Transform back = screen.skinsPanel.transform.Find("BackButton");
            if (back != null)
            {
                Place((RectTransform)back, 0.3f, 0.02f, 0.7f, 0.1f);
                TextMeshProUGUI label = back.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null) Style(label, TextAlignmentOptions.Center);
            }
        }

        // Four cards stacked in the middle
        for (int i = 0; i < screen.cards.Length; i++)
        {
            SkinCard card = screen.cards[i];
            if (card == null) continue;

            float top = 0.86f - i * 0.185f;
            Place((RectTransform)card.transform, 0.06f, top - 0.17f, 0.94f, top);

            if (card.nameText != null)
            {
                Place(card.nameText.rectTransform, 0.03f, 0.6f, 0.62f, 0.95f);
                Style(card.nameText, TextAlignmentOptions.MidlineLeft);
            }
            if (card.descriptionText != null)
            {
                Place(card.descriptionText.rectTransform, 0.03f, 0.3f, 0.62f, 0.6f);
                Style(card.descriptionText, TextAlignmentOptions.MidlineLeft);
            }
            if (card.priceText != null)
            {
                Place(card.priceText.rectTransform, 0.03f, 0.02f, 0.62f, 0.3f);
                Style(card.priceText, TextAlignmentOptions.MidlineLeft);
            }
            if (card.actionButton != null)
            {
                Place((RectTransform)card.actionButton.transform, 0.66f, 0.15f, 0.97f, 0.85f);
                if (card.actionLabel != null)
                    Style(card.actionLabel, TextAlignmentOptions.Center);
            }
        }
    }

    static void Place(RectTransform rt, float minX, float minY, float maxX, float maxY)
    {
        rt.anchorMin = new Vector2(minX, minY);
        rt.anchorMax = new Vector2(maxX, maxY);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;
        Vector3 p = rt.localPosition;
        p.z = 0f;
        rt.localPosition = p;
    }

    static void Style(TextMeshProUGUI t, TextAlignmentOptions align)
    {
        t.alignment = align;
        t.enableAutoSizing = true;
        t.fontSizeMin = 10;
        t.fontSizeMax = 80;
    }
}