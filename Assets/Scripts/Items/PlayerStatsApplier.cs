using UnityEngine;

// Calcula los stats finales = personaje + objetos, y los aplica a los componentes del jugador
public class PlayerStatsApplier : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerMovement playerMovement;

    private CharacterData character;

    private void OnEnable() => inventory.OnChanged += Recalculate;
    private void OnDisable() => inventory.OnChanged -= Recalculate;

    public void Setup(CharacterData data)
    {
        character = data;
        Recalculate();
    }

    public void Recalculate()
    {
        if (character == null) return;
        ItemBonuses b = inventory.GetBonuses();

        playerHealth.SetItemBonuses(b.maxHealth, b.defense);
        playerMovement.BaseSpeedMultiplier = character.moveSpeedMultiplier * (1f + b.moveSpeed);

        PlayerDash dash = playerMovement.GetComponent<PlayerDash>();
        if (dash != null) dash.EvasionMultiplier = character.evasionMultiplier * (1f + b.evasion);

        int damage = Mathf.RoundToInt(character.attackPoints * (1f + b.attackDamage));
        float attackSpeed = character.attackSpeedMultiplier * (1f + b.attackSpeed);

        foreach (ShooterBase shooter in playerMovement.GetComponentsInChildren<ShooterBase>(true))
        {
            shooter.BaseAttackSpeedMultiplier = attackSpeed;
            shooter.BaseAttackDamage = damage;
        }
        MeleeAttack melee = playerMovement.GetComponentInChildren<MeleeAttack>(true);
        if (melee != null)
        {
            melee.BaseAttackSpeedMultiplier = attackSpeed;
            melee.BaseAttackDamage = damage;
        }
    }
}