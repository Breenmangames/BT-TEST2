using UnityEngine;


public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Sound effect clips")]
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip attackClip;
    [SerializeField] private AudioClip deathClip;
    [SerializeField] private AudioClip runningClip;
    [SerializeField] private AudioClip fireEffectClip;

    [Header("Background music")]
    [SerializeField] private AudioClip backgroundMusicClip;

    [Header("Volume")]
    [Range(0f, 1f)] [SerializeField] private float soundEffectsVolume = 1f;
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 1f;

    private AudioSource musicSource;
    private AudioSource[] soundEffectSources;
    private int nextSoundEffectSource;
    private const int SoundEffectSourceCount = 8;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.volume = musicVolume;

        soundEffectSources = new AudioSource[SoundEffectSourceCount];
        for (int i = 0; i < soundEffectSources.Length; i++)
        {
            soundEffectSources[i] = gameObject.AddComponent<AudioSource>();
            soundEffectSources[i].playOnAwake = false;
            soundEffectSources[i].loop = false;
            soundEffectSources[i].volume = soundEffectsVolume;
        }
    }

    private void Start()
    {
        PlayBackgroundMusic();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    
    public void PlayHit() => PlaySoundEffect(hitClip);

    
    public void PlayAttack() => PlaySoundEffect(attackClip);

   
    public void PlayDeath() => PlaySoundEffect(deathClip);

    public void PlayEnemyMovement() => PlaySoundEffect(runningClip);

    public void StopMusic() => musicSource.Stop();
    public void SetRunning(bool isRunning)
    {
        if (soundEffectSources == null || runningClip == null)
            return;

        
        if (runningSource == null)
        {
            runningSource = gameObject.AddComponent<AudioSource>();
            runningSource.playOnAwake = false;
            runningSource.loop = true;
            runningSource.volume = soundEffectsVolume;
        }

        if (isRunning)
        {
            if (!runningSource.isPlaying || runningSource.clip != runningClip)
            {
                runningSource.clip = runningClip;
                runningSource.Play();
            }
        }
        else if (runningSource.isPlaying)
        {
            runningSource.Stop();
        }
    }

    

    public void PlayFireEffect() => PlaySoundEffect(fireEffectClip);

    
    public void PlayBackgroundMusic(AudioClip clip = null)
    {
        if (musicSource == null)
            return;

        AudioClip track = clip != null ? clip : backgroundMusicClip;
        if (track == null)
            return;

        if (musicSource.clip == track && musicSource.isPlaying)
            return;

        musicSource.clip = track;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    public void StopBackgroundMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    public void SetSoundEffectsVolume(float volume)
    {
        soundEffectsVolume = Mathf.Clamp01(volume);
        if (soundEffectSources == null)
            return;

        foreach (AudioSource source in soundEffectSources)
            source.volume = soundEffectsVolume;

        if (runningSource != null)
            runningSource.volume = soundEffectsVolume;
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource != null)
            musicSource.volume = musicVolume;
    }

    private AudioSource runningSource;

    private void PlaySoundEffect(AudioClip clip)
    {
        if (clip == null || soundEffectSources == null || soundEffectSources.Length == 0)
            return;

        AudioSource source = soundEffectSources[nextSoundEffectSource];
        nextSoundEffectSource = (nextSoundEffectSource + 1) % soundEffectSources.Length;
        source.PlayOneShot(clip, soundEffectsVolume);
    }
}
