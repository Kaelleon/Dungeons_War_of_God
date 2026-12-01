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
            if (show) cards[i].Bind(offers[i], frames);
        }

        panel.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(cards[0].gameObject);
        return true;
    }

    private void BuildOffers()
    {
        offers.Clear();
        List<ItemStack> candidates = new List<ItemStack>();

        // Copias base: con slot libre sirven todos; con inventario lleno, solo los que se fusionan
        foreach (ItemData item in itemPool)
        {
            ItemStack offer = new ItemStack { data = item, tier = 0 };
            if (inventory.CanAdd(offer)) candidates.Add(offer);
        }

        // Inventario trabado (lleno y ninguna copia base se fusiona): ofrece copias del mismo
        // nivel de los objetos que ya tiene, para poder subirlos de nivel
        if (candidates.Count == 0)
        {
            foreach (ItemStack held in inventory.Stacks)
            {
                ItemStack offer = new ItemStack { data = held.data, tier = held.tier };
                if (inventory.CanAdd(offer)) candidates.Add(offer);
            }
        }

        for (int i = candidates.Count - 1; i > 0; i--) // mezclar
        {
            int j = Random.Range(0, i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }

        int count = Mathf.Min(3, candidates.Count, cards.Length);
        for (int i = 0; i < count; i++) offers.Add(candidates[i]);
    }

    private void Pick(int index)
    {
        if (index >= offers.Count || !panel.activeSelf) return;
        inventory.Add(offers[index]);
        panel.SetActive(false);
        flow.EndItemChoice();
    }
}