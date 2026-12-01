using UnityEngine;

public class ChestIndicator : MonoBehaviour
{
    [SerializeField] private RectTransform arrow;      // sprite de flecha apuntando hacia ARRIBA
    [SerializeField] private float edgeMargin = 0.06f; // 0.06 = 6% del borde

    private Camera cam;

    private void Update()
    {
        if (cam == null) cam = Camera.main;
        RewardChest chest = FindNearest();
        if (chest == null || cam == null) { arrow.gameObject.SetActive(false); return; }

        Vector3 vp = cam.WorldToViewportPoint(chest.transform.position);
        bool onScreen = vp.x > 0f && vp.x < 1f && vp.y > 0f && vp.y < 1f;
        arrow.gameObject.SetActive(!onScreen);
        if (onScreen) return;

        Vector2 fromCenter = new Vector2(vp.x - 0.5f, vp.y - 0.5f);
        float scale = (0.5f - edgeMargin) / Mathf.Max(Mathf.Abs(fromCenter.x), Mathf.Abs(fromCenter.y));
        Vector2 clamped = new Vector2(0.5f, 0.5f) + fromCenter * scale;

        arrow.anchorMin = arrow.anchorMax = clamped;
        arrow.anchoredPosition = Vector2.zero;

        Vector2 worldDir = chest.transform.position - cam.transform.position;
        float angle = Mathf.Atan2(worldDir.y, worldDir.x) * Mathf.Rad2Deg - 90f;
        arrow.localRotation = Quaternion.Euler(0f, 0f, angle);
    }

    private RewardChest FindNearest()
    {
        RewardChest best = null;
        float bestDist = float.MaxValue;
        Vector3 from = cam != null ? cam.transform.position : Vector3.zero;

        foreach (RewardChest c in RewardChest.All)
        {
            float d = (c.transform.position - from).sqrMagnitude;
            if (d < bestDist) { bestDist = d; best = c; }
        }
        return best;
    }
}