using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource environmentSource;
    
    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip gameplayMusic;
    public AudioClip gameOverMusic;
    
    [Header("Player SFX")]
    public AudioClip jumpSound;
    public AudioClip landingSound;
    public AudioClip[] footstepSounds;
    public AudioClip cleaningSound;
    public AudioClip windowCompleteSound;
    public AudioClip hitSound;
    
    [Header("Game SFX")]
    public AudioClip countdownTick;
    public AudioClip bonusTimeSound;
    public AudioClip gameOverSound;
    
    [Header("Environment SFX")]
    public AudioClip[] fallingObjectSounds;
    public AudioClip windSound;
    public AudioClip[] birdSounds;
    public AudioClip cityAmbience;
    
    [Header("Settings")]
    public float musicVolume = 0.7f;
    public float sfxVolume = 0.8f;
    public float environmentVolume = 0.5f;
    
    public static AudioManager Instance { get; private set; }
    
    private Coroutine footstepCoroutine;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetupAudioSources();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void SetupAudioSources()
    {
        if (musicSource)
        {
            musicSource.volume = musicVolume;
            musicSource.loop = true;
        }
        
        if (sfxSource)
        {
            sfxSource.volume = sfxVolume;
        }
        
        if (environmentSource)
        {
            environmentSource.volume = environmentVolume;
            environmentSource.loop = true;
        }
    }
    
    void Start()
    {
        // Start city ambience
        if (environmentSource && cityAmbience)
        {
            environmentSource.clip = cityAmbience;
            environmentSource.Play();
        }
        
        SubscribeToEvents();
    }
    
    void SubscribeToEvents()
    {
        // Find and subscribe to player events
        var playerController = FindObjectOfType<PlayerController>();
        if (playerController)
        {
            playerController.OnJump += PlayJumpSound;
            playerController.OnGroundedChanged += HandleGroundedChanged;
        }
        
        var hitResponder = FindObjectOfType<PlayerHitResponder>();
        if (hitResponder)
        {
            hitResponder.OnPlayerHit += PlayHitSound;
        }
        
        // Subscribe to window cleaning events
        foreach (var window in FindObjectsOfType<CleanableWindow>())
        {
            window.OnCleanStarted += (w) => PlayCleaningSound();
            window.OnCleanCompleted += (w) => PlayWindowCompleteSound();
        }
        
        // Subscribe to timer events
        var gameTimer = FindObjectOfType<GameTimer>();
        if (gameTimer)
        {
            gameTimer.OnTimeOut += PlayGameOverSound;
        }
    }
    
    // Music Methods
    public void PlayMenuMusic()
    {
        PlayMusic(menuMusic);
    }
    
    public void PlayGameplayMusic()
    {
        PlayMusic(gameplayMusic);
    }
    
    public void PlayGameOverMusic()
    {
        PlayMusic(gameOverMusic);
    }
    
    void PlayMusic(AudioClip clip)
    {
        if (!musicSource || !clip) return;
        
        if (musicSource.clip != clip)
        {
            musicSource.clip = clip;
            musicSource.Play();
        }
    }
    
    // SFX Methods
    public void PlayJumpSound()
    {
        PlaySFX(jumpSound);
    }
    
    public void PlayLandingSound()
    {
        PlaySFX(landingSound);
    }
    
    public void PlayCleaningSound()
    {
        PlaySFX(cleaningSound);
    }
    
    public void PlayWindowCompleteSound()
    {
        PlaySFX(windowCompleteSound);
    }
    
    public void PlayHitSound()
    {
        PlaySFX(hitSound);
    }
    
    public void PlayCountdownTick()
    {
        PlaySFX(countdownTick);
    }
    
    public void PlayBonusTimeSound()
    {
        PlaySFX(bonusTimeSound);
    }
    
    public void PlayGameOverSound()
    {
        PlaySFX(gameOverSound);
    }
    
    public void PlayFallingObjectSound()
    {
        if (fallingObjectSounds.Length > 0)
        {
            AudioClip randomSound = fallingObjectSounds[Random.Range(0, fallingObjectSounds.Length)];
            PlaySFX(randomSound);
        }
    }
    
    public void PlayBirdSound()
    {
        if (birdSounds.Length > 0)
        {
            AudioClip randomBird = birdSounds[Random.Range(0, birdSounds.Length)];
            PlaySFX(randomBird);
        }
    }
    
    void PlaySFX(AudioClip clip)
    {
        if (sfxSource && clip)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    
    // Event Handlers
    void HandleGroundedChanged(bool grounded)
    {
        if (grounded)
        {
            PlayLandingSound();
            StartFootsteps();
        }
        else
        {
            StopFootsteps();
        }
    }
    
    void StartFootsteps()
    {
        if (footstepCoroutine == null && footstepSounds.Length > 0)
        {
            footstepCoroutine = StartCoroutine(FootstepLoop());
        }
    }
    
    void StopFootsteps()
    {
        if (footstepCoroutine != null)
        {
            StopCoroutine(footstepCoroutine);
            footstepCoroutine = null;
        }
    }
    
    IEnumerator FootstepLoop()
    {
        while (true)
        {
            var playerController = FindObjectOfType<PlayerController>();
            if (playerController && Mathf.Abs(playerController.HorizontalSpeed()) > 0.1f && playerController.IsGrounded())
            {
                AudioClip footstep = footstepSounds[Random.Range(0, footstepSounds.Length)];
                PlaySFX(footstep);
                yield return new WaitForSeconds(0.3f); // Adjust timing as needed
            }
            else
            {
                yield return new WaitForSeconds(0.1f);
            }
        }
    }
    
    // Volume Controls
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (musicSource) musicSource.volume = musicVolume;
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource) sfxSource.volume = sfxVolume;
    }
    
    public void SetEnvironmentVolume(float volume)
    {
        environmentVolume = Mathf.Clamp01(volume);
        if (environmentSource) environmentSource.volume = environmentVolume;
    }
}