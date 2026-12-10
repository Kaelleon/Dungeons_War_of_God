using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private Image frame;               // marco según el nivel
    [SerializeField] private Image cardBackground;      // fondo de la carta (puede ser la Image de la raíz)
    [SerializeField] private TMP_Text nameText;         // opcional
    [SerializeField] private TMP_Text levelText;        // opcional
    [SerializeField] private TMP_Text descriptionText;  // opcional (pausa y cofre)
    [SerializeField] private GameObject highlight;      // opcional (solo cartas del cofre)
    [SerializeField] private bool hideWhenEmpty;

    private Sprite defaultBackground;
    private bool defaultCaptured;

    // extraInfo: si no es null reemplaza la linea de "para subir de nivel" (cartas del cofre)
    public void Bind(ItemStack stack, ItemFrameSet frames, string extraInfo = null)
    {
        bool has = stack != null && stack.data != null;

        if (hideWhenEmpty) gameObject.SetActive(has);

        icon.enabled = has;
        if (has) icon.sprite = stack.data.icon;

        // Fondo: el del objeto, o el del prefab si el objeto no tiene uno.
        // Se guarda el original en el primer Bind (las cartas del cofre empiezan desactivadas)
        if (cardBackground != null)
        {
            if (!defaultCaptured) { defaultBackground = cardBackground.sprite; defaultCaptured = true; }
            cardBackground.sprite = has && stack.data.cardBackground != null
                ? stack.data.cardBackground
                : defaultBackground;
        }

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

            descriptionText.text = stack.data.description + "\n" + stack.data.GetStatsText(stack.tier, stack.xp) + "\n" + upgrade;
        }
    }

    public void OnSelect(BaseEventData e) { if (highlight != null) highlight.SetActive(true); }
    public void OnDeselect(BaseEventData e) { if (highlight != null) highlight.SetActive(false); }
    public void OnPointerEnter(PointerEventData e) => EventSystem.current.SetSelectedGameObject(gameObject);
}