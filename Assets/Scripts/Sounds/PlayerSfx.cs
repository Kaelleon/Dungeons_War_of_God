using UnityEngine;

public class PlayerSfx : MonoBehaviour
{
    [SerializeField] private MeleeAttack melee;
    [SerializeField] private PlayerAbilities abilities;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private PlayerDash dash;

    [SerializeField] private AudioClip meleeSwing, meleeHit, hurt, death, dashClip;
    [SerializeField] private AudioClip[] abilityClips = new AudioClip[3];

    private int lastHealth = -1;

    private void OnEnable()
    {
        if (melee != null) { melee.OnAttackStarted += OnSwing; melee.OnAttackHit += OnMeleeHit; }
        if (abilities != null) abilities.OnAbilityUsed += OnAbility;
        if (health != null) { health.OnHealthChanged += OnHealth; health.OnDied += OnDied; }
        if (dash != null) dash.OnDashStarted += OnDash;
    }

    private void OnDisable()
    {
        if (melee != null) { melee.OnAttackStarted -= OnSwing; melee.OnAttackHit -= OnMeleeHit; }
        if (abilities != null) abilities.OnAbilityUsed -= OnAbility;
        if (health != null) { health.OnHealthChanged -= OnHealth; health.OnDied -= OnDied; }
        if (dash != null) dash.OnDashStarted -= OnDash;
    }

    private void OnSwing(Vector2 dir) => AudioManager.PlaySfx(meleeSwing);
    private void OnMeleeHit(int count) { if (count > 0) AudioManager.PlaySfx(meleeHit); }
    private void OnDash() => AudioManager.PlaySfx(dashClip);
    private void OnDied() => AudioManager.PlaySfx(death);

    private void OnAbility(int index)
    {
        if (index >= 0 && index < abilityClips.Length) AudioManager.PlaySfx(abilityClips[index]);
    }

    private void OnHealth(int current, int max)
    {
        if (lastHealth >= 0 && current < lastHealth) AudioManager.PlaySfx(hurt);
        lastHealth = current;
    }
}