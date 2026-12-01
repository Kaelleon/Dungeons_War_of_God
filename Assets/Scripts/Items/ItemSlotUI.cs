using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private Image frame;               // marco según el nivel
    [SerializeField] private TMP_Text nameText;         // opcional
    [SerializeField] private TMP_Text levelText;        // opcional
    [SerializeField] private TMP_Text descriptionText;  // opcional (pausa y cofre)
    [SerializeField] private GameObject highlight;      // opcional (solo cartas del cofre)

    // extraInfo: si no es null reemplaza la linea de "para subir de nivel" (cartas del cofre)
    public void Bind(ItemStack stack, ItemFrameSet frames, string extraInfo = null)
    {
        bool has = stack != null && stack.data != null;

        icon.enabled = has;
        if (has) icon.sprite = stack.data.icon;

        Sprite frameSprite = has && frames != null ? frames.Get(stack.tier) : null;
        if (frame != null)
        {
            frame.sprite = frameSprite;
            frame.enabled = frameSprite != null; // nivel 0 = sin marco
        }

        if (nameText != null) nameText.text = has ? stack.data.itemName : "";
        if (levelText != null) levelText.text = has && stack.tier > 0 ? "Nivel " + stack.tier : "";

        if (descriptionText != null)
        {
            if (!has) { descriptionText.text = ""; return; }

            string upgrade = extraInfo != null
                ? extraInfo
                : stack.tier >= ItemData.MaxTier
                    ? "Nivel máximo"
                    : "Para subir de nivel faltan " + (ItemData.CopiesAtTier(stack.tier) - stack.xp) + " copia(s) del objeto base";

            descriptionText.text = stack.data.description + stack.data.GetStatsText(stack.tier) + "\n" + upgrade;
        }
    }

    public void OnSelect(BaseEventData e) { if (highlight != null) highlight.SetActive(true); }
    public void OnDeselect(BaseEventData e) { if (highlight != null) highlight.SetActive(false); }
    public void OnPointerEnter(PointerEventData e) => EventSystem.current.SetSelectedGameObject(gameObject);
}