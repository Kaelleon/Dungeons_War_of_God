using UnityEngine;

public class DifficultyScaler : MonoBehaviour
{
    [SerializeField] private ArcadeGameLoop gameLoop;

    [Header("Por jefe derrotado")]
    [SerializeField] private float healthPerLevel = 0.4f;
    [SerializeField] private float damagePerLevel = 0.25f;
    [SerializeField] private float speedPerLevel = 0.06f;
    [SerializeField] private float spawnRatePerLevel = 0.1f;

    [Header("Por minuto sobrevivido")]
    [SerializeField] private float healthPerMinute = 0.1f;
    [SerializeField] private float speedPerMinute = 0.02f;

    [Header("Topes")]
    [SerializeField] private float maxSpeedMultiplier = 1.6f;
    [SerializeField] private float minSpawnIntervalMultiplier = 0.4f;

    private float Minutes => gameLoop.timeSurvived / 60f;

    public float HealthMultiplier => 1f + gameLoop.difficultyLevel * healthPerLevel + Minutes * healthPerMinute;
    public float DamageMultiplier => 1f + gameLoop.difficultyLevel * damagePerLevel;
    public float SpeedMultiplier => Mathf.Min(maxSpeedMultiplier,
        1f + gameLoop.difficultyLevel * speedPerLevel + Minutes * speedPerMinute);
    public float SpawnIntervalMultiplier => Mathf.Max(minSpawnIntervalMultiplier,
        1f - gameLoop.difficultyLevel * spawnRatePerLevel);

    // Se llama justo después del Instantiate, antes de que corra el Start() del enemigo
    public void Apply(GameObject enemy)
    {
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (health != null) health.maxHealth = Mathf.RoundToInt(health.maxHealth * HealthMultiplier);

        BossHealth boss = enemy.GetComponent<BossHealth>();
        if (boss != null) boss.maxHealth = Mathf.RoundToInt(boss.maxHealth * HealthMultiplier);

        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        if (ai != null)
        {
            ai.moveSpeed *= SpeedMultiplier;
            ai.damage = Mathf.RoundToInt(ai.damage * DamageMultiplier);
        }
    }
}