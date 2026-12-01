using UnityEngine;

[CreateAssetMenu(fileName = "ItemFrameSet", menuName = "Game/Item Frame Set")]
public class ItemFrameSet : ScriptableObject
{
    [Tooltip("Índice = nivel. El 0 (base) se deja vacío = sin marco. 1 bronce, 2 plata, 3 oro")]
    public Sprite[] frames = new Sprite[ItemData.MaxTier + 1];

    public Sprite Get(int tier) => tier >= 0 && tier < frames.Length ? frames[tier] : null;
}