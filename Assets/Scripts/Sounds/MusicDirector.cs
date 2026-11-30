using UnityEngine;

public class MusicDirector : MonoBehaviour
{
    [SerializeField] private ArcadeGameLoop gameLoop;
    [SerializeField] private AudioClip phase1Music, phase2Music, climaxMusic, bossMusic;

    private void OnEnable() => gameLoop.OnPhaseChanged += HandlePhase;
    private void OnDisable() => gameLoop.OnPhaseChanged -= HandlePhase;

    // Si falta un clip, sigue sonando el anterior
    private void HandlePhase(ArcadeGameLoop.GamePhase phase)
    {
        switch (phase)
        {
            case ArcadeGameLoop.GamePhase.Fase1: AudioManager.PlayMusic(phase1Music); break;
            case ArcadeGameLoop.GamePhase.Fase2: AudioManager.PlayMusic(phase2Music); break;
            case ArcadeGameLoop.GamePhase.Climax: AudioManager.PlayMusic(climaxMusic); break;
            case ArcadeGameLoop.GamePhase.Jefe: AudioManager.PlayMusic(bossMusic); break;
            case ArcadeGameLoop.GamePhase.GameOver: AudioManager.StopMusic(); break;
        }
    }
}