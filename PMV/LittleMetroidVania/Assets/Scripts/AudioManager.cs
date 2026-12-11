using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("SFX Clips")]
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private AudioClip shotClip;
    [SerializeField] private AudioClip liveClip;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] private AudioClip menuButtonClip;
    [SerializeField] private AudioClip pauseClip;
    [SerializeField] private AudioClip unpauseClip;
    [SerializeField] private AudioClip owlClip;

    [Header("Music Clips")]
    [SerializeField] private AudioClip menuMusicClip;
    [SerializeField] private AudioClip levelMusicClip;

    [Header("Volume")]
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.4f;

    private AudioSource sfxSource;
    private AudioSource musicSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfxSource = GetComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;
        sfxSource.volume = sfxVolume;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.volume = musicVolume;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    private void PlayMusicForScene(string sceneName)
    {
        if (sceneName.StartsWith("Level"))
        {
            PlayMusic(levelMusicClip);
        }
        else if (sceneName == "EndLevel")
        {
            musicSource.Stop();
            musicSource.clip = null;
        }
        else
        {
            PlayMusic(menuMusicClip);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    public void PauseMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Pause();
        }
    }

    public void ResumeMusic()
    {
        if (musicSource != null && musicSource.clip != null)
        {
            musicSource.UnPause();
        }
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }

    public void PlayJump() => PlaySFX(jumpClip);
    public void PlayShot() => PlaySFX(shotClip);
    public void PlayLive() => PlaySFX(liveClip);
    public void PlayDeath() => PlaySFX(deathClip);
    public void PlayExplosion() => PlaySFX(explosionClip);
    public void PlayGameOver() => PlaySFX(gameOverClip);
    public void PlayMenuButton() => PlaySFX(menuButtonClip);
    public void PlayPause() => PlaySFX(pauseClip);
    public void PlayUnpause() => PlaySFX(unpauseClip);
    public void PlayOwl() => PlaySFX(owlClip);
}