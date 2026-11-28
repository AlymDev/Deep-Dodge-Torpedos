using UnityEngine;

public class SkinApplier : MonoBehaviour
{
    [Header("Testing")]
    [Tooltip("-1 = use the skin selected in the menu. 0-3 = force a skin for testing.")]
    public int forceSkin = -1;

    [Tooltip("0 = use the skin's real interval (30 s). Set e.g. 5 to test the Guardian quickly.")]
    public float testShieldInterval = 0f;

    [Header("References (auto-found if empty)")]
    public Transform visualModel;
    public SubmarineController controller;
    public CoinMagnet magnet;
    public PlayerPowerUps powerUps;

    private int skin;
    private float shieldTimer;

    void Awake()
    {
        if (controller == null) controller = GetComponent<SubmarineController>();
        if (magnet == null) magnet = GetComponent<CoinMagnet>();
        if (powerUps == null) powerUps = GetComponent<PlayerPowerUps>();
        if (visualModel == null) visualModel = transform.Find("VisualModel");

        skin = forceSkin >= 0
            ? Mathf.Clamp(forceSkin, 0, SkinData.SkinCount - 1)
            : SkinData.SelectedSkin;

        ApplyTint();
        ApplyPerks();
    }

    void ApplyTint()
    {
        if (visualModel == null) return;

        Color tint = SkinData.Tints[skin];
        foreach (Renderer r in visualModel.GetComponentsInChildren<Renderer>())
        {
            // r.material makes a copy for this object, so the asset is not changed
            foreach (Material m in r.materials)
            {
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", tint);
                else if (m.HasProperty("_Color")) m.SetColor("_Color", tint);
            }
        }
    }

    void ApplyPerks()
    {
        if (controller != null)
            controller.speedMultiplier = 1f + SkinData.SpeedBonus[skin];

        if (magnet != null)
            magnet.radius = SkinData.MagnetRadius[skin];

        shieldTimer = GetShieldInterval();
    }

    float GetShieldInterval()
    {
        if (testShieldInterval > 0f && skin == 3) return testShieldInterval;
        return SkinData.FreeShieldInterval[skin];
    }

    void Update()
    {
        float interval = GetShieldInterval();
        if (interval <= 0f || powerUps == null) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        shieldTimer -= Time.deltaTime;
        if (shieldTimer <= 0f)
        {
            powerUps.GiveShield(powerUps.shieldDuration);
            shieldTimer = interval;
        }
    }
}