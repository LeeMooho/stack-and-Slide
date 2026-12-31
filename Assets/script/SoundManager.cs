using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioSource  audioSource;
    public AudioClip Click;
    public AudioClip Effect;

    public static SoundManager instance;


    void Awake()
    {
        if(SoundManager.instance == null) {
            SoundManager.instance = this;
        }
    }
    public void PlayClickSound()
    {
        audioSource.PlayOneShot(Click);
    }
    public void PlayEffectSound() {
        audioSource.PlayOneShot(Effect);
    }
}
