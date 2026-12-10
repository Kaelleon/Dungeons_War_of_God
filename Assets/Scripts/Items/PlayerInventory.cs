using System;
using System.Collections.Generic;
using UnityEngine;

public struct ItemBonuses
{
    public int maxHealth;
    public float defense, moveSpeed, attackDamage, attackSpeed, evasion;
}

public class PlayerInventory : MonoBehaviour
{
    public static PlayerInventory Instance { get; private set; }

    private void Awake() => Instance = this;
    private void OnDestroy() { if (Instance == this) Instance = null; }
    public const int MaxSlots = 3;

    private readonly List<ItemStack> stacks = new List<ItemStack>();
    public IReadOnlyList<ItemStack> Stacks => stacks;
    public bool HasFreeSlot => stacks.Count < MaxSlots;

    public event Action OnChanged;

    // El objeto que ya tiene el jugador (solo hay un stack por objeto), o null
    public ItemStack Find(ItemData data) => stacks.Find(s => s.data == data);

    // Una oferta del cofre siempre es una copia base. Sirve si:
    //  - el jugador ya tiene ese objeto y aun no esta al maximo (la copia se suma como XP), o
    //  - es un objeto nuevo y hay slot libre
    public bool CanAdd(ItemStack offer)
    {
        ItemStack held = Find(offer.data);
        if (held != null) return held.tier < ItemData.MaxTier;
        return HasFreeSlot;
    }

    public bool Add(ItemStack offer)
    {
        if (!CanAdd(offer)) return false;

        ItemStack held = Find(offer.data);
        if (held == null)
        {
            stacks.Add(new ItemStack { data = offer.data, tier = 0, xp = 0 });
        }
        else
        {
            // Se toma como XP: nivel N necesita 2^N copias base para subir al siguiente
            held.xp++;
            if (held.xp >= ItemData.CopiesAtTier(held.tier))
            {
                held.xp = 0;
                held.tier++;
            }
        }

        OnChanged?.Invoke();
        return true;
    }

    public ItemBonuses GetBonuses()
    {
        ItemBonuses b = new ItemBonuses();
        foreach (ItemStack s in stacks)
        {
            float m = ItemData.StatMultiplier(s.tier, s.xp);
            b.maxHealth += Mathf.RoundToInt(s.data.maxHealthBonus * m);
            b.defense += s.data.defenseBonus * m;
            b.moveSpeed += s.data.moveSpeedBonus * m;
            b.attackDamage += s.data.attackDamageBonus * m;
            b.attackSpeed += s.data.attackSpeedBonus * m;
            b.evasion += s.data.evasionBonus * m;
        }
        return b;
    }
}