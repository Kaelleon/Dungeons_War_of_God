using UnityEngine;

public static class ItemEffects
{
    // Lo llaman los ataques normales del jugador cada vez que golpean a un enemigo
    public static void OnPlayerHit(GameObject enemy)
    {
        PlayerInventory inventory = PlayerInventory.Instance;
        if (inventory == null || enemy == null) return;

        foreach (ItemStack stack in inventory.Stacks)
        {
            ItemData item = stack.data;
            if (item == null || item.effect == StatusEffectType.None) continue;
            if (Random.value > item.EffectChanceAt(stack.tier)) continue;

            StatusEffectReceiver receiver = enemy.GetComponent<StatusEffectReceiver>();
            if (receiver == null) receiver = enemy.AddComponent<StatusEffectReceiver>();

            receiver.Apply(item.effect, item.EffectDurationAt(stack.tier), item.EffectPowerAt(stack.tier));
        }
    }
}