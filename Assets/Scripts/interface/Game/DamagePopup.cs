using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    private static DamagePopup prefab;
    private static readonly Queue<DamagePopup> pool = new Queue<DamagePopup>();

    [SerializeField] private TextMeshPro text;
    [SerializeField] private float lifetime = 0.7f;
    [SerializeField] private float riseSpeed = 1.5f;

    private float age;
    private Color color;

    public static void Spawn(Vector3 position, int amount, Color? textColor = null)
        => Spawn(position, amount.ToString(), textColor);

    public static void Spawn(Vector3 position, string label, Color? textColor = null)
    {
        if (prefab == null) prefab = Resources.Load<DamagePopup>("DamagePopup");
        if (prefab == null) return;

        DamagePopup popup = null;
        while (pool.Count > 0 && popup == null) popup = pool.Dequeue();
        if (popup == null) popup = Instantiate(prefab);

        popup.Play(position + (Vector3)(Random.insideUnitCircle * 0.25f), label, textColor ?? Color.white);
    }

    private void Play(Vector3 position, string label, Color textColor)
    {
        transform.position = position;
        text.text = label;
        color = textColor;
        text.color = color;
        age = 0f;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.up * (riseSpeed * Time.deltaTime);

        float k = Mathf.Clamp01(age / lifetime);
        text.color = new Color(color.r, color.g, color.b, 1f - k * k);

        if (age >= lifetime)
        {
            gameObject.SetActive(false);
            pool.Enqueue(this);
        }
    }
}