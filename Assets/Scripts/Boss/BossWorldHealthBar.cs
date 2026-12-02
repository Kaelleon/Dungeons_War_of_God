using UnityEngine;
using UnityEngine.UI;

// Barra de vida que flota sobre el jefe. Va en un Canvas World Space hijo del prefab del Boss
public class BossWorldHealthBar : MonoBehaviour
{
    [SerializeField] private Image fill;               // Image tipo Filled
    [SerializeField] private float padding = 0.3f;     // separación sobre el borde superior del jefe (unidades de mundo)

    private BossHealth boss;
    private Transform bossTransform;
    private Vector3 baseScale;

    // Punto de anclaje en espacio local del jefe (centro horizontal y borde superior del collider)
    private Vector3 localAnchor;

    private void Awake()
    {
        boss = GetComponentInParent<BossHealth>();
        bossTransform = boss != null ? boss.transform : transform.parent;
        baseScale = transform.localScale;
        fill.fillAmount = 1f;

        // Usa el collider del jefe para centrarse en el dibujo y no en el origen del objeto
        BoxCollider2D box = bossTransform.GetComponent<BoxCollider2D>();
        if (box != null)
            localAnchor = new Vector3(box.offset.x, box.offset.y + box.size.y * 0.5f, 0f);
        else
            localAnchor = Vector3.zero; // sin collider: usa el origen del jefe
    }

    private void OnEnable()
    {
        if (boss != null) boss.OnHealthChanged += UpdateBar;
    }

    private void OnDisable()
    {
        if (boss != null) boss.OnHealthChanged -= UpdateBar;
    }

    private void UpdateBar(int current, int max)
    {
        fill.fillAmount = (float)current / Mathf.Max(1, max);
    }

    private void LateUpdate()
    {
        if (bossTransform == null) return;

        // TransformPoint tiene en cuenta la escala del jefe y si se voltea
        transform.rotation = Quaternion.identity;
        transform.position = bossTransform.TransformPoint(localAnchor) + Vector3.up * padding;

        // Mantiene el tamaño de la barra aunque el jefe tenga otra escala o se espeje
        Vector3 p = bossTransform.lossyScale;
        if (p.x != 0f && p.y != 0f)
            transform.localScale = new Vector3(baseScale.x / Mathf.Abs(p.x), baseScale.y / Mathf.Abs(p.y), baseScale.z);
    }
}