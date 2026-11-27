using UnityEngine;

// Único lugar donde se decide si el jugador ataca cuerpo a cuerpo o a distancia.
// Lo usan GameFlowManager (al empezar) y las habilidades que cambian el estilo temporalmente.
public static class AttackStyleSwitcher
{
    public static void Apply(Transform player, AttackStyle style)
    {
        MeleeAttack melee = player.GetComponentInChildren<MeleeAttack>(true);
        ShootOnClick ranged = player.GetComponentInChildren<ShootOnClick>(true);

        bool useRanged = style == AttackStyle.Ranged;
        if (melee != null) melee.enabled = !useRanged;
        if (ranged != null) ranged.enabled = useRanged;
    }
}