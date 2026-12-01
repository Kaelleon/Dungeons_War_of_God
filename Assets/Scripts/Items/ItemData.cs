using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Info")]
    public string itemName;
    [TextArea(2, 4)] public string description;
    public Sprite icon;

    [Header("Bonos por copia base (se multiplican por 2^nivel)")]
    public int maxHealthBonus;        // vida máxima
    public float defenseBonus;        // puntos de defensa (%)
    public float moveSpeedBonus;      // 0.1 = +10%
    public float attackDamageBonus;
    public float attackSpeedBonus;
    public float evasionBonus;

    public const int MaxTier = 3;     // 0 = base, 1 = bronce, 2 = plata, 3 = oro
    public static int CopiesAtTier(int tier) => 1 << tier; // 1, 2, 4, 8

    public string GetStatsText(int tier)
    {
        int c = CopiesAtTier(tier);
        var lines = new List<string>();
        if (maxHealthBonus != 0) lines.Add($"+{maxHealthBonus * c} vida");
        if (defenseBonus != 0) lines.Add($"+{defenseBonus * c:0.#}% defensa");
        if (moveSpeedBonus != 0) lines.Add($"+{moveSpeedBonus * c * 100f:0.#}% velocidad");
        if (attackDamageBonus != 0) lines.Add($"+{attackDamageBonus * c * 100f:0.#}% daño");
        if (attackSpeedBonus != 0) lines.Add($"+{attackSpeedBonus * c * 100f:0.#}% vel. de ataque");
        if (evasionBonus != 0) lines.Add($"+{evasionBonus * c * 100f:0.#}% evasión");
        return string.Join("\n", lines);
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