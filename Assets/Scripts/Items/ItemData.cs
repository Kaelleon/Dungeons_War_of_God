using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Info")]
    public string itemName;
    [TextArea(2, 4)] public string description;
    public Sprite icon;
    public Sprite cardBackground;     // fondo de la carta (si está vacío, se usa el del prefab)

    [Header("Bonos por copia base")]
    public int maxHealthBonus;        // vida máxima
    public float defenseBonus;        // puntos de defensa (%)
    public float moveSpeedBonus;      // 0.1 = +10%
    public float attackDamageBonus;
    public float attackSpeedBonus;
    public float evasionBonus;

    [Header("Efecto al golpear (opcional)")]
    public StatusEffectType effect = StatusEffectType.None;
    [Range(0f, 1f)] public float effectChance = 0.25f;  // probabilidad por golpe (nivel 0)
    public float effectDuration = 3f;                    // segundos
    [Tooltip("Veneno/Fuego: daño por segundo. Congelación: ralentización de 0 a 1 (0.4 = -40% de velocidad)")]
    public float effectPower = 5f;

    public const int MaxTier = 4;     // 0 = base, 1 = bronce, 2 = plata, 3 = oro, 4 = diamante

    // Copias necesarias para subir: Base->Bronce (2), Bronce->Plata (3), Plata->Oro (5), Oro->Diamante (8)
    private static readonly int[] CopiesToUpgrade = { 2, 3, 5, 8 };
    public static int CopiesAtTier(int tier) =>
        tier >= 0 && tier < CopiesToUpgrade.Length ? CopiesToUpgrade[tier] : 0;

    // Salto fuerte por rango + pequeño empujón (+15% del valor base) por cada copia fusionada
    private static readonly float[] TierMultipliers = { 1f, 2f, 3.5f, 6f, 10f };
    private const float BonusPerFusedCopy = 0.15f;

    public static float StatMultiplier(int tier, int xp = 0)
    {
        float baseMult = tier >= 0 && tier < TierMultipliers.Length ? TierMultipliers[tier] : TierMultipliers[^1];
        return baseMult + xp * BonusPerFusedCopy;
    }

    // El efecto mejora con el nivel, para que la probabilidad no pase de 90%
    public float EffectChanceAt(int tier) => Mathf.Min(0.9f, effectChance * (1f + 0.4f * tier));
    public float EffectDurationAt(int tier) => effectDuration + 0.5f * tier;
    public float EffectPowerAt(int tier)
    {
        if (effect == StatusEffectType.Freeze) return Mathf.Min(1f, effectPower + 0.1f * tier);
        return effectPower * (1f + 0.6f * tier);
    }

    public string GetStatsText(int tier, int xp = 0)
    {
        float m = StatMultiplier(tier, xp);
        var lines = new List<string>();
        if (maxHealthBonus != 0) lines.Add($"+{Mathf.RoundToInt(maxHealthBonus * m)} vida");
        if (defenseBonus != 0) lines.Add($"+{defenseBonus * m:0.#}% defensa");
        if (moveSpeedBonus != 0) lines.Add($"+{moveSpeedBonus * m * 100f:0.#}% velocidad");
        if (attackDamageBonus != 0) lines.Add($"+{attackDamageBonus * m * 100f:0.#}% daño");
        if (attackSpeedBonus != 0) lines.Add($"+{attackSpeedBonus * m * 100f:0.#}% vel. de ataque");
        if (evasionBonus != 0) lines.Add($"+{evasionBonus * m * 100f:0.#}% evasión");

        string effectLine = GetEffectText(tier);
        if (effectLine.Length > 0) lines.Add(effectLine);

        return string.Join("\n", lines);
    }

    public string GetEffectText(int tier)
    {
        string chance = Mathf.RoundToInt(EffectChanceAt(tier) * 100f) + "%";
        float duration = EffectDurationAt(tier);
        float power = EffectPowerAt(tier);

        switch (effect)
        {
            case StatusEffectType.Poison:
                return $"{chance} de envenenar: {power:0.#} de daño/s por {duration:0.#} s";
            case StatusEffectType.Burn:
                return $"{chance} de quemar: {power:0.#} de daño/s por {duration:0.#} s";
            case StatusEffectType.Freeze:
                return $"{chance} de congelar: -{Mathf.RoundToInt(Mathf.Clamp01(power) * 100f)}% de velocidad por {duration:0.#} s";
            default:
                return "";
        }
    }
}

// Un objeto del inventario (o una oferta del cofre) con su nivel
[System.Serializable]
public class ItemStack
{
    public ItemData data;
    public int tier;
    public int xp;   // copias base acumuladas hacia el siguiente nivel
}