using UnityEngine;

public class ItemBarHUD : MonoBehaviour
{
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private ItemFrameSet frames;
    [SerializeField] private ItemSlotUI[] slots; // 3

    private void OnEnable()
    {
        inventory.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable() => inventory.OnChanged -= Refresh;

    private void Refresh()
    {
        for (int i = 0; i < slots.Length; i++)
            slots[i].Bind(i < inventory.Stacks.Count ? inventory.Stacks[i] : null, frames);
    }
}