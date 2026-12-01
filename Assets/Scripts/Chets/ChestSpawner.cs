using UnityEngine;

public class ChestSpawner : MonoBehaviour
{
    [SerializeField] private ArcadeGameLoop gameLoop;
    [SerializeField] private GameObject chestPrefab;
    [SerializeField] private Collider2D arenaBounds;
    [SerializeField] private int killsPerChest = 25;
    [SerializeField] private int maxChestsAtOnce = 2;
    [SerializeField] private float edgeMargin = 2f;

    private int nextChestAtKills;

    private void Start() => nextChestAtKills = killsPerChest;
    private void OnEnable() => gameLoop.OnKillRegistered += HandleKill;
    private void OnDisable() => gameLoop.OnKillRegistered -= HandleKill;

    private void HandleKill(int totalKills)
    {
        if (totalKills < nextChestAtKills) return;
        nextChestAtKills += killsPerChest;
        if (RewardChest.All.Count >= maxChestsAtOnce) return;

        Bounds b = arenaBounds.bounds;
        Vector2 pos = new Vector2(
            Random.Range(b.min.x + edgeMargin, b.max.x - edgeMargin),
            Random.Range(b.min.y + edgeMargin, b.max.y - edgeMargin));
        Instantiate(chestPrefab, pos, Quaternion.identity);
    }
}