using UnityEngine;

public enum StatusEffectType { None, Poison, Freeze, Burn }

// Lo implementan los scripts de salud que aceptan daño por efectos (sin aturdir ni empujar)
public interface IEffectDamageable
{
    void TakeEffectDamage(int amount, Color popupColor);
}

// Se agrega solo al enemigo la primera vez que recibe un efecto
public class StatusEffectReceiver : MonoBehaviour
{
    private class Effect
    {
        public float remaining;
        public float power;      // veneno/fuego: daño por segundo. Congelación: ralentización (0 a 1)
        public float carry;      // fracción de daño acumulada entre ticks
        public float tickTimer;
    }

    private const float TickInterval = 0.5f;
    private static readonly Color PoisonColor = new Color(0.45f, 0.9f, 0.35f);
    private static readonly Color BurnColor = new Color(1f, 0.55f, 0.15f);
    private static readonly Color FreezeColor = new Color(0.55f, 0.8f, 1f);

    private readonly Effect poison = new Effect();
    private readonly Effect burn = new Effect();
    private readonly Effect freeze = new Effect();

    private IEffectDamageable damageable;
    private EnemyAI ai;
    private Animator animator;
    private SpriteRenderer sprite;
    private float baseMoveSpeed;
    private bool slowApplied;
    private bool tinted;
    private bool isBoss;

    private void Awake()
    {
        damageable = GetComponent<IEffectDamageable>();
        ai = GetComponent<EnemyAI>();
        animator = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        isBoss = GetComponent<BossHealth>() != null;
    }

    public void Apply(StatusEffectType type, float duration, float power)
    {
        Effect e = GetEffect(type);
        if (e == null) return;

        if (type == StatusEffectType.Freeze && isBoss) power = Mathf.Min(power, 0.4f); // el jefe no se inmoviliza

        e.remaining = Mathf.Max(e.remaining, duration); // reaplicar refresca la duración
        e.power = Mathf.Max(e.power, power);            // se queda con el más fuerte
    }

    private Effect GetEffect(StatusEffectType type)
    {
        switch (type)
        {
            case StatusEffectType.Poison: return poison;
            case StatusEffectType.Burn: return burn;
            case StatusEffectType.Freeze: return freeze;
            default: return null;
        }
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        TickDamage(poison, dt, PoisonColor);
        TickDamage(burn, dt, BurnColor);
        TickFreeze(dt);
        UpdateTint();
    }

    private void TickDamage(Effect e, float dt, Color popupColor)
    {
        if (e.remaining <= 0f) { e.power = 0f; e.carry = 0f; e.tickTimer = 0f; return; }

        e.remaining -= dt;
        e.tickTimer += dt;
        if (e.tickTimer < TickInterval) return;

        e.tickTimer -= TickInterval;
        e.carry += e.power * TickInterval;
        int dmg = Mathf.FloorToInt(e.carry);
        if (dmg < 1) return;

        e.carry -= dmg;
        if (damageable != null) damageable.TakeEffectDamage(dmg, popupColor);
    }

    private void TickFreeze(float dt)
    {
        if (freeze.remaining > 0f)
        {
            freeze.remaining -= dt;
            float slow = Mathf.Clamp01(freeze.power);

            if (ai != null)
            {
                if (!slowApplied) { baseMoveSpeed = ai.moveSpeed; slowApplied = true; }
                ai.moveSpeed = baseMoveSpeed * (1f - slow);
            }
            if (animator != null) animator.speed = Mathf.Max(0f, 1f - slow);
        }
        else if (slowApplied)
        {
            slowApplied = false;
            freeze.power = 0f;
            if (ai != null) ai.moveSpeed = baseMoveSpeed;
            if (animator != null) animator.speed = 1f;
        }
    }

    private void UpdateTint()
    {
        if (sprite == null) return;
        // no pisa el aviso rojo del ataque
        if (ai != null && ai.currentState == EnemyAI.EnemyState.Attacking) return;

        Color tint = Color.white;
        bool any = false;

        if (burn.remaining > 0f) { tint = BurnColor; any = true; }
        else if (poison.remaining > 0f) { tint = PoisonColor; any = true; }

        if (freeze.remaining > 0f) { tint = any ? Color.Lerp(tint, FreezeColor, 0.5f) : FreezeColor; any = true; }

        if (any) { sprite.color = Color.Lerp(Color.white, tint, 0.6f); tinted = true; }
        else if (tinted) { sprite.color = Color.white; tinted = false; }
    }
}