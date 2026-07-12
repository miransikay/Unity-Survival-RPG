using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; set; }

    public float EffectsVolume { get; private set; } = 1f;
    public event System.Action<float> OnEffectsVolumeChanged;

    // Videodaki gibi her sesin kendi AudioSource (hoparlör) bileşeni var
    public AudioSource dropItemSound;
    public AudioSource craftingSound;
    public AudioSource toolSwingSound;
    public AudioSource chopSound;
    public AudioSource pickupItemSound;
    public AudioSource grassWalkSound;
    
    public AudioSource startingZoneBGMusic;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    // Videodaki mantık: Fonksiyon AudioSource bekliyor
    public void PlaySound(AudioSource soundToPlay)
    {
        if (soundToPlay != null && !soundToPlay.isPlaying)
        {
            soundToPlay.Play();
        }
    }
    
    // Used to stop the walking sound (required by PlayerMovement)
    public void StopSound(AudioSource soundToStop)
    {
        if (soundToStop != null && soundToStop.isPlaying)
        {
            soundToStop.Stop();
        }
    }

    public void ChangeMasterVolume(float value)
    {
        AudioListener.volume = value;
    }

    public void ChangeMusicVolume(float value)
    {
        if (startingZoneBGMusic != null)
        {
            startingZoneBGMusic.volume = value;
        }
    }

    public void ChangeEffectsVolume(float value)
    {
        EffectsVolume = value;

        // Update local SFX sources
        SetSourceVolume(dropItemSound, value);
        SetSourceVolume(craftingSound, value);
        SetSourceVolume(toolSwingSound, value);
        SetSourceVolume(chopSound, value);
        SetSourceVolume(pickupItemSound, value);
        SetSourceVolume(grassWalkSound, value);

        // Notify others (Animals, etc.)
        OnEffectsVolumeChanged?.Invoke(value);
    }

    private void SetSourceVolume(AudioSource source, float value)
    {
        if (source != null) source.volume = value;
    }
}