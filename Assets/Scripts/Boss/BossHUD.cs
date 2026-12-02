using System.Collections;
using UnityEngine;

public class BossHUD : MonoBehaviour
{
    [SerializeField] private ArcadeGameLoop gameLoop;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private CanvasGroup banner;     // "¡JEFE!"
    [SerializeField] private float bannerSeconds = 2f;

    private BossHealth boss;

    private void Awake()
    {
        banner.alpha = 0f;
    }

    private void OnEnable() => gameLoop.OnBossSpawnRequested += HandleBossRequested;
    private void OnDisable() => gameLoop.OnBossSpawnRequested -= HandleBossRequested;

    private void HandleBossRequested() => StartCoroutine(BossRoutine());

    private IEnumerator BossRoutine()
    {
        yield return null; // espera a que el Spawner instancie al jefe
        boss = FindFirstObjectByType<BossHealth>();
        if (boss == null) yield break;

        boss.OnDied += HandleBossDied;
        cameraFollow.SetZoomedOut(true);

        yield return Fade(0f, 1f, 0.3f);
        yield return new WaitForSecondsRealtime(bannerSeconds);
        yield return Fade(1f, 0f, 0.5f);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            banner.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        banner.alpha = to;
    }

    private void HandleBossDied()
    {
        if (boss != null)
        {
            boss.OnDied -= HandleBossDied;
            boss = null;
        }
        cameraFollow.SetZoomedOut(false);
    }
}