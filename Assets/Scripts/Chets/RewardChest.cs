using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardChest : MonoBehaviour
{
    public static readonly List<RewardChest> All = new List<RewardChest>();

    [Header("Recompensas")]
    public int healAmount = 50;
    [SerializeField] private AudioClip openClip;

    [Header("Animación de apertura")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] openFrames;          // de cerrado a abierto, en orden
    [SerializeField] private float frameTime = 0.08f;
    [SerializeField] private float delayBeforePanel = 0.25f; // pausa con el cofre ya abierto
    [Header("Efecto de curación")]
    [SerializeField] private GameObject healVfxPrefab;   // prefab con ParticleSystem (opcional)
    [SerializeField] private Color healColor = new Color(0.35f, 1f, 0.45f);
    [SerializeField] private float popupHeight = 1.2f;

    private bool isOpening;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    public void OpenChest(GameObject player)
    {
        if (isOpening) return;

        // Solo se abre si se está jugando (no en pausa, Game Over, etc.)
        GameFlowManager flow = FindFirstObjectByType<GameFlowManager>();
        if (flow != null && flow.State != GameFlowManager.GameState.Playing) return;

        StartCoroutine(OpenRoutine(player));
    }

    private IEnumerator OpenRoutine(GameObject player)
    {
        isOpening = true;
        All.Remove(this); // la flecha indicadora ya no apunta a este cofre

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null) 
        {
            int healed = health.Heal(healAmount);
            if (healed > 0) PlayHealEffect(player, healed);
        }
        AudioManager.PlaySfx(openClip);

        // Animación
        if (spriteRenderer != null && openFrames != null && openFrames.Length > 0)
        {
            foreach (Sprite frame in openFrames)
            {
                spriteRenderer.sprite = frame;
                yield return new WaitForSeconds(frameTime);
            }
        }
        else
        {
            yield return Pop(); // si no hay frames, un "salto" de escala
        }

        yield return new WaitForSeconds(delayBeforePanel);

        // Ahora sí, el panel de objetos (si justo se pausó, espera a poder abrirlo)
        ItemChoiceController choice = FindFirstObjectByType<ItemChoiceController>();
        while (choice != null && !choice.Open()) yield return null;

        Destroy(gameObject);
    }

    private IEnumerator Pop()
    {
        Vector3 start = transform.localScale;
        float t = 0f, duration = 0.3f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            transform.localScale = start * (1f + 0.25f * Mathf.Sin(k * Mathf.PI));
            yield return null;
        }
        transform.localScale = start;
    }

    private void PlayHealEffect(GameObject player, int healed)
    {
        DamagePopup.Spawn(player.transform.position + Vector3.up * popupHeight,
                          "+" + healed, healColor);

        if (healVfxPrefab != null)
        {
            GameObject vfx = Instantiate(healVfxPrefab, player.transform);
            vfx.transform.localPosition = Vector3.zero;
        }
    }
}