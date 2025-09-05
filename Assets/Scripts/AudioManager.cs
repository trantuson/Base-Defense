using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource MusicAudioSource;
    public AudioSource SFXAudioSource;

    public AudioClip musicClip;
    public AudioClip arrowClip;
    public AudioClip dieClip;
    public AudioClip bulletClip;
    public AudioClip gameOverClip;

    private void Start()
    {
        MusicAudioSource.clip = musicClip;
        MusicAudioSource.Play();
    }
    public void PlaySFX(AudioClip clip)
    {
        SFXAudioSource.clip = clip;
        SFXAudioSource.PlayOneShot(clip);
    }
}
