using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private ArcadeGameLoop gameLoop;
    [SerializeField] private float invulnerabilitySeconds = 0.5f; //evita morir en un solo frame

    public int MaxHealth { get; private set; }
    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }
    private int invulnerabilityLocks;
    public bool IsInvulnerable => invulnerabilityLocks > 0;
    public void PushInvulnerability() => invulnerabilityLocks++;
    public void PopInvulnerability() => invulnerabilityLocks = Mathf.Max(0, invulnerabilityLocks - 1);

    public event Action<int, int> OnHealthChanged; //vida actual, vida máxima
    public event Action OnDied;

    private float defensePercent;
    private float invulnerableUntil;

    private int baseMaxHealth;
    private float baseDefense;  

    public void Initialize(CharacterData data)
    {
        baseMaxHealth = data.maxHealth;
        baseDefense = data.defensePercent;
        MaxHealth = data.maxHealth;
        CurrentHealth = MaxHealth;
        defensePercent = data.defensePercent;
        IsDead = false;
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void SetItemBonuses(int healthBonus, float defenseBonus)
    {
        int newMax = baseMaxHealth + healthBonus;
        int gained = newMax - MaxHealth;
        MaxHealth = newMax;
        if (gained > 0) CurrentHealth += gained; // subir la vida máxima también cura esa cantidad
        CurrentHealth = Mathf.Min(CurrentHealth, MaxHealth);
        defensePercent = Mathf.Min(80f, baseDefense + defenseBonus);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void TakeDamage(int rawDamage)
    {
        if (IsDead || IsInvulnerable || Time.time < invulnerableUntil) return;

        int damage = Mathf.Max(1, Mathf.RoundToInt(rawDamage * (1f - defensePercent / 100f)));
        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        invulnerableUntil = Time.time + invulnerabilitySeconds;

        gameLoop.RegisterPlayerDamage(); //el combo vuelve a x1
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth == 0)
        {
            IsDead = true;
            OnDied?.Invoke();
        }
    }   

    public int Heal(int amount) //orbes de curación de los cofres
    {
        if (IsDead) return 0;
        int before = CurrentHealth;
        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        return CurrentHealth - before;
    }

#if UNITY_EDITOR
    private void Update()
    {
        //atajo de prueba: K = recibir 25 de daño
        if (Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
            TakeDamage(25);
    }
#endif
}