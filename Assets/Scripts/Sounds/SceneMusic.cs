using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    [SerializeField] private AudioClip clip;
    private void Start() => AudioManager.PlayMusic(clip);
}