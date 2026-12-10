using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Hercules_H1_Embestida", menuName = "Habilidades/Hercules Embestida")]
public class HerculesChargeAbility : AbilityLogic
{
    [Header("Configuración de Embestida")]
    public float dashSpeed = 20f;
    public float duration = 0.4f;
    public int damage = 30;
    public float knockbackForce = 15f; // Fuerza con la que los hace retroceder
    public float hitboxRadius = 1.5f;  // Tamaño del área de colisión frontal

    [Header("VFX")]
    public GameObject chargeVfxPrefab;

    public override void Activate(Transform playerTransform)
    {
        GetRunner(playerTransform).StartCoroutine(ChargeRoutine(playerTransform));
    }

    private IEnumerator ChargeRoutine(Transform player)
    {
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (movement == null || rb == null) yield break;

        // 1. Bloquear control e inmunizar durante la embestida
        movement.CanMove = false;
        if (health != null) health.PushInvulnerability();

        // 2. Determinar la dirección de carga (hacia donde se movía, o derecha por defecto)
        Vector2 dir = rb.linearVelocity.normalized;
        if (dir == Vector2.zero) dir = Vector2.right;

        if (chargeVfxPrefab != null)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            GameObject visual = Instantiate(chargeVfxPrefab, player.position, Quaternion.Euler(0f, 0f, angle));
            SpriteRenderer sr = visual.GetComponentInChildren<SpriteRenderer>();
            if (sr != null && dir.x < 0f) sr.flipY = true;
            Destroy(visual, 0.8f);
        }

        // Lista para recordar a quiénes ya atropellamos y no hacerles daño múltiple
        HashSet<GameObject> enemiesHit = new HashSet<GameObject>();
        float timer = 0f;

        int finalDamage = ScaleDamage(damage);

        // 3. Ejecutar el trayecto
        while (timer < duration)
        {
            rb.linearVelocity = dir * dashSpeed; // Arrastre físico de Hércules

            // Detectar enemigos en el camino
            Collider2D[] hits = Physics2D.OverlapCircleAll(player.position, hitboxRadius);
            foreach (Collider2D hit in hits)
            {
                if (hit.CompareTag("Enemy"))
                {
                    // Si el enemigo tiene un Rigidbody, usamos su GameObject principal
                    GameObject enemyObj = hit.attachedRigidbody != null ? hit.attachedRigidbody.gameObject : hit.gameObject;

                    // Si es la primera vez que lo tocamos en esta embestida:
                    if (enemiesHit.Add(enemyObj))
                    {
                        // Le hacemos daño y lo hacemos retroceder en la misma dirección de nuestro dash
                        hit.GetComponent<EnemyHealth>()?.TakeDamage(finalDamage, dir * knockbackForce);
                        hit.GetComponent<BossHealth>()?.TakeDamage(finalDamage, dir);
                    }
                }
            }

            timer += Time.deltaTime;
            yield return null; // Esperar al siguiente frame
        }

        // 4. Restaurar estado normal al terminar
        if (health != null) health.PopInvulnerability();
        movement.CanMove = true;
    }
}
