using UnityEngine;

// Heredamos de AbilityData para que encaje perfectamente en tu CharacterData actual
public abstract class AbilityLogic : AbilityData
{
    protected static MonoBehaviour GetRunner(Transform player) => player.GetComponent<PlayerAbilities>();

    [Header("Lógica de Combate")]
    public float cooldown = 5f;

    [Header("Audio")]
    public AudioClip abilitySound;

    // Método abstracto que cada dios programará a su manera
    public abstract void Activate(Transform playerTransform);
}