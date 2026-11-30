using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;

    public static AudioManager Instance
    {
        get
        {
            if (instance == null) new GameObject("AudioManager").AddComponent<AudioManager>();
            return instance;
        }
    }

    [Range(0f, 1f)][SerializeField] private float musicVolume = 0.5f;
    [Range(0f, 1f)][SerializeField] private float sfxVolume = 0.8f;
    [SerializeField] private float minRepeatInterval = 0.05f; // evita 20 sonidos idénticos en el mismo frame

    private AudioSource musicSource, sfxSource, uiSource;
    private AudioClip currentMusic;
    private Coroutine musicRoutine;
    private readonly Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        uiSource = gameObject.AddComponent<AudioSource>(); // suena aunque el juego esté en pausa
        uiSource.playOnAwake = false;
        uiSource.ignoreListenerPause = true;
    }

    public static void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        AudioManager m = Instance;
        float now = Time.unscaledTime;
        if (m.lastPlayed.TryGetValue(clip, out float last) && now - last < m.minRepeatInterval) return;
        m.lastPlayed[clip] = now;
        m.sfxSource.PlayOneShot(clip, volume * m.sfxVolume);
    }

    public static void PlayUi(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        Instance.uiSource.PlayOneShot(clip, volume * Instance.sfxVolume);
    }

    public static void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        AudioManager m = Instance;
        if (m.currentMusic == clip) return;
        m.RunMusic(m.SwitchMusic(clip));
    }

    public static void StopMusic() => Instance.RunMusic(Instance.SwitchMusic(null));

    private void RunMusic(IEnumerator routine)
    {
        if (musicRoutine != null) StopCoroutine(musicRoutine);
        musicRoutine = StartCoroutine(routine);
    }

    private IEnumerator SwitchMusic(AudioClip clip)
    {
        currentMusic = clip;
        yield return FadeMusic(musicSource.volume, 0f, 0.6f);
        musicSource.Stop();
        musicSource.clip = clip;
        if (clip == null) yield break;

        musicSource.Play();
        yield return FadeMusic(0f, musicVolume, 0.6f);
    }

    private IEnumerator FadeMusic(float from, float to, float duration)
    {
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            musicSource.volume = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        musicSource.volume = to;
    }
}