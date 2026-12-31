using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Option : MonoBehaviour
{
    public Slider BGMVolume;
    public Slider EffectVolume;

    public GameObject OptionMenu;



    public AudioSource BGM;
    public AudioSource Effect;
    public AudioSource Effect2;

    private float BGMVol;
    private float EffectVol;

    void Start()
    {
        BGMVol = PlayerPrefs.GetFloat("BGMVol", 1f);
        BGMVolume.value = BGMVol;
        BGM.volume = BGMVolume.value;

        EffectVol = PlayerPrefs.GetFloat("EffectVol", 1f);
        EffectVolume.value = EffectVol;
        Effect.volume = EffectVolume.value;
        Effect2.volume = EffectVolume.value;
    }

    void Update()
    {
        SoundSlider();
    }


    public void SoundSlider() {
        BGM.volume = BGMVolume.value;
        Effect.volume = EffectVolume.value;
        Effect2.volume = EffectVolume.value;

        BGMVol = BGMVolume.value;
        EffectVol = EffectVolume.value;


        PlayerPrefs.SetFloat("BGMVol", BGMVol);
        PlayerPrefs.SetFloat("EffectVol", EffectVol);

    }

   
    public void OpenOptionMenu() {
        OptionMenu.SetActive(true);
    }


    public void CloseOptionMenu() {
        OptionMenu.SetActive(false);
    }

}
