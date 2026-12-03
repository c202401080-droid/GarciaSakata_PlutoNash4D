using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// In case I forget how to add sfx https://www.youtube.com/watch?v=g5WT91Sn3hg

public enum SoundType
{
    BUTTON,
    VALVE,
    ZAP,
    GREENZAP,
    SHOCK,
    ROAR

}

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundList;
    private static SoundManager instance;
    private AudioSource audioSource;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public static void PlaySound(SoundType sound, float volume = 1)
    {

        instance.audioSource.PlayOneShot(instance.soundList[(int)sound], volume);

    }

    public static void StopSound(SoundType sound)
    {
        if (instance == null || instance.audioSource == null) return;
        instance.audioSource.Stop();
    }

}
