using UnityEngine;

public class CoinMagnet : MonoBehaviour
{
    [Tooltip("0 = magnet off. The Collector skin sets this to 10.")]
    public float radius = 0f;

    public float pullSpeed = 25f;

    void Update()
    {
        if (radius <= 0f) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        CoinPickup[] coins = FindObjectsByType<CoinPickup>(FindObjectsSortMode.None);
        float radiusSqr = radius * radius;

        foreach (CoinPickup coin in coins)
        {
            Vector3 toPlayer = transform.position - coin.transform.position;
            if (toPlayer.sqrMagnitude > radiusSqr) continue;

            coin.transform.position = Vector3.MoveTowards(
                coin.transform.position,
                transform.position,
                pullSpeed * Time.deltaTime);
        }
    }
}