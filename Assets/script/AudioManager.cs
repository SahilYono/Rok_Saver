using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource moveSoundSource; // Separate source for looping move sound

    [Header("Audio Clips")]
    public AudioClip menuMusic;
    public AudioClip playerMoveSound;
    public AudioClip playerDestroySound;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Create audio sources if not assigned
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.playOnAwake = false;
            }

            if (moveSoundSource == null)
            {
                moveSoundSource = gameObject.AddComponent<AudioSource>();
                moveSoundSource.loop = true; // Loop the move sound
                moveSoundSource.playOnAwake = false;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Play background music
    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;

        if (musicSource.clip != clip)
        {
            musicSource.clip = clip;
            musicSource.Play();
        }
        else if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    // Stop background music
    public void StopMusic()
    {
        musicSource.Stop();
    }

    // Play menu music specifically
    public void PlayMenuMusic()
    {
        PlayMusic(menuMusic);
    }

    // Play sound effect once
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    // Start playing player move sound (looped)
    public void PlayPlayerMove()
    {
        if (playerMoveSound != null && !moveSoundSource.isPlaying)
        {
            moveSoundSource.clip = playerMoveSound;
            moveSoundSource.Play();
        }
    }

    // Stop playing player move sound
    public void StopPlayerMove()
    {
        if (moveSoundSource != null && moveSoundSource.isPlaying)
        {
            moveSoundSource.Stop();
        }
    }

    // Play player destroy sound
    public void PlayPlayerDestroy()
    {
        PlaySFX(playerDestroySound);
    }
}