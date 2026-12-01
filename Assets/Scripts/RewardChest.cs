using System.Collections.Generic;
using UnityEngine;

public class RewardChest : MonoBehaviour
{
    public static readonly List<RewardChest> All = new List<RewardChest>();

    [Header("Recompensas")]
    public int healAmount = 50;
    [SerializeField] private AudioClip openClip;

    private bool isOpened;

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    public void OpenChest(GameObject player)
    {
        if (isOpened) return;

        // Abre el panel de 3 objetos (detiene el juego). Si no se puede ahora, el cofre se queda
        ItemChoiceController choice = FindFirstObjectByType<ItemChoiceController>();
        if (choice != null && !choice.Open()) return;

        isOpened = true;

        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null) health.Heal(healAmount);

        AudioManager.PlaySfx(openClip);
        Destroy(gameObject);
    }
}