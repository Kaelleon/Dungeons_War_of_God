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
    public const int MaxSlots = 3;

    private readonly List<ItemStack> stacks = new List<ItemStack>();
    public IReadOnlyList<ItemStack> Stacks => stacks;
    public bool HasFreeSlot => stacks.Count < MaxSlots;

    public event Action OnChanged;

    // Cabe si hay slot libre o si se fusiona con uno igual del mismo nivel
    public bool CanAdd(ItemStack offer)
    {
        if (HasFreeSlot) return true;
        return stacks.Exists(s => s.data == offer.data && s.tier == offer.tier && s.tier < ItemData.MaxTier);
    }

    public bool Add(ItemStack offer)
    {
        if (!CanAdd(offer)) return false;
        stacks.Add(new ItemStack { data = offer.data, tier = offer.tier });
        MergeAll();
        OnChanged?.Invoke();
        return true;
    }

    // Estilo 2048: dos iguales del mismo nivel -> uno del nivel siguiente (se repite en cadena)
    private void MergeAll()
    {
        bool merged = true;
        while (merged)
        {
            merged = false;
            for (int i = 0; i < stacks.Count && !merged; i++)
                for (int j = i + 1; j < stacks.Count && !merged; j++)
                {
                    if (stacks[i].data == stacks[j].data && stacks[i].tier == stacks[j].tier
                        && stacks[i].tier < ItemData.MaxTier)
                    {
                        stacks[i].tier++;
                        stacks.RemoveAt(j);
                        merged = true;
                    }
                }
        }
    }

    public ItemBonuses GetBonuses()
    {
        ItemBonuses b = new ItemBonuses();
        foreach (ItemStack s in stacks)
        {
            int c = ItemData.CopiesAtTier(s.tier);
            b.maxHealth += s.data.maxHealthBonus * c;
            b.defense += s.data.defenseBonus * c;
            b.moveSpeed += s.data.moveSpeedBonus * c;
            b.attackDamage += s.data.attackDamageBonus * c;
            b.attackSpeed += s.data.attackSpeedBonus * c;
            b.evasion += s.data.evasionBonus * c;
        }
        return b;
    }
}