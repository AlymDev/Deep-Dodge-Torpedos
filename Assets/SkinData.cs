using UnityEngine;

public static class SkinData
{
    public const int SkinCount = 4;

    const string CoinsKey = "TotalCoins";
    const string SelectedKey = "SelectedSkin";
    const string UnlockedPrefix = "SkinUnlocked_";

    // Index: 0 = Classic, 1 = Racer, 2 = Collector, 3 = Guardian
    public static readonly string[] Names =
    {
        "Classic", "Racer", "Collector", "Guardian"
    };

    public static readonly string[] Descriptions =
    {
        "The original submarine.",
        "+15% speed",
        "Coin magnet (radius 10)",
        "Free shield every 30 s"
    };

    // Prices are paid with the banked score (see BankScore)
    public static readonly int[] Prices = { 0, 500, 1000, 1500 };

    public static readonly Color[] Tints =
    {
        Color.white,
        new Color(1f, 0.3f, 0.3f),    // red
        new Color(1f, 0.85f, 0.2f),   // gold
        new Color(0.3f, 0.6f, 1f)     // blue
    };

    // Perks
    public static readonly float[] SpeedBonus = { 0f, 0.15f, 0f, 0f };
    public static readonly float[] MagnetRadius = { 0f, 0f, 10f, 0f };
    public static readonly float[] FreeShieldInterval = { 0f, 0f, 0f, 30f };

    static int Clamp(int index)
    {
        return Mathf.Clamp(index, 0, SkinCount - 1);
    }

    // ---------- Coins (banked score) ----------
    public static int TotalCoins
    {
        get { return PlayerPrefs.GetInt(CoinsKey, 0); }
    }

    public static void AddCoins(int amount)
    {
        if (amount <= 0) return;
        PlayerPrefs.SetInt(CoinsKey, TotalCoins + amount);
        PlayerPrefs.Save();
    }

    // Call ONCE when a run ends: adds the final score to the total.
    public static void BankScore(int score)
    {
        AddCoins(score);
    }

    // ---------- Unlock / select ----------
    public static bool IsUnlocked(int index)
    {
        index = Clamp(index);
        if (index == 0) return true; // Classic is always free
        return PlayerPrefs.GetInt(UnlockedPrefix + index, 0) == 1;
    }

    public static int SelectedSkin
    {
        get
        {
            int s = Clamp(PlayerPrefs.GetInt(SelectedKey, 0));
            return IsUnlocked(s) ? s : 0;
        }
    }

    public static bool CanAfford(int index)
    {
        return TotalCoins >= Prices[Clamp(index)];
    }

    // Returns true if the skin was bought.
    public static bool TryBuy(int index)
    {
        index = Clamp(index);
        if (IsUnlocked(index)) return false;
        if (!CanAfford(index)) return false;

        PlayerPrefs.SetInt(CoinsKey, TotalCoins - Prices[index]);
        PlayerPrefs.SetInt(UnlockedPrefix + index, 1);
        PlayerPrefs.Save();
        return true;
    }

    // Returns true if the skin was selected.
    public static bool Select(int index)
    {
        index = Clamp(index);
        if (!IsUnlocked(index)) return false;

        PlayerPrefs.SetInt(SelectedKey, index);
        PlayerPrefs.Save();
        return true;
    }
}