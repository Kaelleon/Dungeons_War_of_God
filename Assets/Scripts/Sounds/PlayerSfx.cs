using UnityEngine;

public class PlayerSfx : MonoBehaviour
{
    [SerializeField] private MeleeAttack melee;
    [SerializeField] private PlayerAbilities abilities;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private PlayerDash dash;

    [SerializeField] private AudioClip meleeHit, hurt, death, dashClip;

    private CharacterData currentCharacter;
    private int lastHealth = -1;

    public void SetCharacter(CharacterData character)
    {
        currentCharacter = character;
    }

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

    private void OnSwing(Vector2 dir)
    {
        if (currentCharacter != null && currentCharacter.attackSound != null)
            AudioManager.PlaySfx(currentCharacter.attackSound);
    }
    private void OnMeleeHit(int count) { if (count > 0) AudioManager.PlaySfx(meleeHit); }
    private void OnDash() => AudioManager.PlaySfx(dashClip);
    private void OnDied() => AudioManager.PlaySfx(death);

    private void OnAbility(int index)
    {
        if (currentCharacter == null) return;

        AudioClip clip = null;
        if (index == 0) clip = currentCharacter.ability1Sound;
        else if (index == 1) clip = currentCharacter.ability2Sound;
        else if (index == 2) clip = currentCharacter.ability3Sound;

        if (clip != null) AudioManager.PlaySfx(clip);
    }

    private void OnHealth(int current, int max)
    {
        if (lastHealth >= 0 && current < lastHealth) AudioManager.PlaySfx(hurt);
        lastHealth = current;
    }
}