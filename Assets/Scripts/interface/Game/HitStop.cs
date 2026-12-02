using System.Collections;
using UnityEngine;

public class HitStop : MonoBehaviour
{
    private static HitStop instance;

    [SerializeField] private GameFlowManager flow;
    private Coroutine routine;

    private void Awake() => instance = this;
    private void OnDestroy() { if (instance == this) instance = null; }

    public static void Request(float seconds)
    {
        if (instance != null) instance.Run(seconds);
    }

    private void Run(float seconds)
    {
        // solo durante la partida: no pisa la pausa, la elección de objeto ni el Game Over
        if (flow.State != GameFlowManager.GameState.Playing || routine != null) return;
        routine = StartCoroutine(Freeze(seconds));
    }

    private IEnumerator Freeze(float seconds)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(seconds);
        if (flow.State == GameFlowManager.GameState.Playing) Time.timeScale = 1f;
        routine = null;
    }
}