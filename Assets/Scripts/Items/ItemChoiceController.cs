using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemChoiceController : MonoBehaviour
{
    [SerializeField] private GameFlowManager flow;
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private ItemFrameSet frames;
    [SerializeField] private ItemData[] itemPool;
    [SerializeField] private GameObject panel;
    [SerializeField] private ItemSlotUI[] cards;   // 3 cartas, cada una con un Button

    private readonly List<ItemStack> offers = new List<ItemStack>();

    private void Awake()
    {
        panel.SetActive(false);
        for (int i = 0; i < cards.Length; i++)
        {
            int index = i;
            cards[i].GetComponent<Button>().onClick.AddListener(() => Pick(index));
        }
    }

    // Lo llama el cofre. false = no se pudo abrir ahora (pausa, Game Over...)
    public bool Open()
    {
        if (flow.State != GameFlowManager.GameState.Playing) return false;

        BuildOffers();
        if (offers.Count == 0) return true; // nada que ofrecer: el cofre solo cura

        flow.BeginItemChoice();

        for (int i = 0; i < cards.Length; i++)
        {
            bool show = i < offers.Count;
            cards[i].gameObject.SetActive(show);
            if (show) cards[i].Bind(offers[i], frames, BuildOfferInfo(offers[i]));
        }

        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(cards[0].gameObject);
        return true;
    }

    // Siempre se ofrecen copias base (nivel 0). Si el jugador ya tiene el objeto, la copia
    // elegida se suma como XP de ese objeto; si no, ocupa un slot libre.
    // Con inventario lleno solo salen los objetos que ya tiene y aun no estan al maximo.
    private void BuildOffers()
    {
        offers.Clear();
        List<ItemStack> candidates = new List<ItemStack>();

        foreach (ItemData item in itemPool)
        {
            ItemStack offer = new ItemStack { data = item, tier = 0 };
            if (inventory.CanAdd(offer)) candidates.Add(offer);
        }

        for (int i = candidates.Count - 1; i > 0; i--) // mezclar
        {
            int j = Random.Range(0, i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }

        int count = Mathf.Min(3, candidates.Count, cards.Length);
        for (int i = 0; i < count; i++) offers.Add(candidates[i]);
    }

    // Texto de la carta: que pasara si el jugador la elige
    private string BuildOfferInfo(ItemStack offer)
    {
        ItemStack held = inventory.Find(offer.data);
        if (held == null) return "Objeto nuevo";

        int need = ItemData.CopiesAtTier(held.tier);
        return "Ya lo tienes (nivel " + held.tier + "): suma 1 copia (" + (held.xp + 1) + "/" + need + " para el siguiente nivel)";
    }

    private void Pick(int index)
    {
        if (index >= offers.Count || !panel.activeSelf) return;
        inventory.Add(offers[index]);
        panel.SetActive(false);
        flow.EndItemChoice();
    }
}