using UnityEngine;
using System.Collections.Generic;
using static useless.AudioManager;

public class NewAudioManager : MonoBehaviour
{
    AudioSource audioSource;
    [SerializeField] public List<AudioClip> audioClips = new List<AudioClip>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void PlaySound(AudioClip toPlay)
    {
        audioSource.volume = 0.5f;
        audioSource.PlayOneShot(toPlay);
    }
    public void PlaySoundWithInt(int i)
    {
        AudioClip toPlay = audioClips[i];
        PlaySound(toPlay);
    }
    public void PlayAttackSound()
    {
        int clipNum = Random.Range(0,5);
        AudioClip toPlay = audioClips[clipNum];
        PlaySound(toPlay);
    }
    public void PlayVictory()
    {
        int clipNum = Random.Range(5,10);
        AudioClip toPlay = audioClips[clipNum];
        PlaySound(toPlay);
    }

    // Player get hit sfx
    public void PlayImpactSound()
    {
        int clipNum = Random.Range(10, 13);
        AudioClip toPlay = audioClips[clipNum];
        PlaySound(toPlay);
    }
    public void PlayWallHitSound()
    {
        AudioClip toPlay = audioClips[0];
        PlaySound(toPlay);
    }
    
}
