using UnityEngine;

[RequireComponent(typeof(EnemyMeleeAttack))]
public class EnemySfx : MonoBehaviour
{
    [SerializeField] private AudioClip windupClip, hitClip;
    private EnemyMeleeAttack attack;

    private void Awake() => attack = GetComponent<EnemyMeleeAttack>();
    private void OnEnable() { attack.OnAttackStarted += OnStarted; attack.OnAttackHit += OnHit; }
    private void OnDisable() { attack.OnAttackStarted -= OnStarted; attack.OnAttackHit -= OnHit; }

    private void OnStarted() => AudioManager.PlaySfx(windupClip, 0.5f);
    private void OnHit() => AudioManager.PlaySfx(hitClip, 0.6f);
}