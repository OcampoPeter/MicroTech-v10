using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("Audio Setup")]
    public AudioSource bgmSource;
    public AudioClip defaultBGM;

    [Header("Settings")]
    [Range(0f, 1f)] public float defaultVolume = 0.35f;
    public float fadeDuration = 0.6f;
    public string tsRoomSceneName = "TS Room";
    public bool muteInTSRoom = true;

    private Coroutine fadeRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
        }

        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.spatialBlend = 0f;
        bgmSource.volume = defaultVolume;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        PlayTrackForScene(SceneManager.GetActiveScene().name, instant: true);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayTrackForScene(scene.name, instant: false);
    }

    public void PlayTrackForScene(string sceneName, bool instant = false)
    {
        if (muteInTSRoom && sceneName == tsRoomSceneName)
        {
            StopBGM(instant);
            return;
        }

        PlayTrack(defaultBGM, instant);
    }

    public void PlayTrack(AudioClip newClip, bool instant = false)
    {
        if (newClip == null || bgmSource == null) return;

        if (bgmSource.clip == newClip && bgmSource.isPlaying)
            return;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        if (instant || fadeDuration <= 0f)
        {
            bgmSource.clip = newClip;
            bgmSource.volume = defaultVolume;
            bgmSource.Play();
        }
        else
        {
            fadeRoutine = StartCoroutine(CrossfadeToClip(newClip));
        }
    }

    public void StopBGM(bool instant = false)
    {
        if (bgmSource == null) return;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        if (instant || fadeDuration <= 0f || !bgmSource.isPlaying)
        {
            bgmSource.Stop();
            bgmSource.volume = defaultVolume;
        }
        else
        {
            fadeRoutine = StartCoroutine(FadeOutAndStop());
        }
    }

    private IEnumerator FadeOutAndStop()
    {
        float startVolume = bgmSource.volume;
        for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            bgmSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
        }

        bgmSource.Stop();
        bgmSource.volume = defaultVolume;
        fadeRoutine = null;
    }

    private IEnumerator CrossfadeToClip(AudioClip newClip)
    {
        float halfDuration = fadeDuration * 0.5f;
        float startVolume = bgmSource.volume;

        if (bgmSource.isPlaying)
        {
            for (float t = 0f; t < halfDuration; t += Time.unscaledDeltaTime)
            {
                bgmSource.volume = Mathf.Lerp(startVolume, 0f, t / halfDuration);
                yield return null;
            }
            bgmSource.Stop();
        }

        bgmSource.clip = newClip;
        bgmSource.Play();

        for (float t = 0f; t < halfDuration; t += Time.unscaledDeltaTime)
        {
            bgmSource.volume = Mathf.Lerp(0f, defaultVolume, t / halfDuration);
            yield return null;
        }

        bgmSource.volume = defaultVolume;
        fadeRoutine = null;
    }

    public void SetVolume(float volume)
    {
        defaultVolume = Mathf.Clamp01(volume);
        if (bgmSource != null && fadeRoutine == null && bgmSource.isPlaying)
        {
            bgmSource.volume = defaultVolume;
        }
    }
}