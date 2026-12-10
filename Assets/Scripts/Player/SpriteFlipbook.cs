using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class SpriteFlipbook : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float frameTime = 0.06f;
    [SerializeField] private bool loop;
    [SerializeField] private bool destroyOnEnd = true;
    [SerializeField] private bool useUnscaledTime;   // actívalo si el panel de objetos lo congela

    private SpriteRenderer sr;
    private float timer;
    private int index;

    private void Awake() => sr = GetComponent<SpriteRenderer>();

    private void OnEnable()
    {
        index = 0;
        timer = 0f;
        if (frames != null && frames.Length > 0) sr.sprite = frames[0];
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0) return;

        timer += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        while (timer >= frameTime)
        {
            timer -= frameTime;
            index++;

            if (index >= frames.Length)
            {
                if (loop) index = 0;
                else
                {
                    if (destroyOnEnd) Destroy(gameObject); else enabled = false;
                    return;
                }
            }
            sr.sprite = frames[index];
        }
    }
}