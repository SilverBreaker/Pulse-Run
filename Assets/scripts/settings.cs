using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.InferenceEngine.Tokenization;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine.UI;
using Newtonsoft.Json.Bson;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Audio;
using static UnityEngine.Rendering.DebugUI;

public class settings: MonoBehaviour
{

    
    public GameObject popupforreset;
    public AudioMixer mixer;
    public AudioSource click;
    public AudioSource Toggle;


    public Slider mastlside;
    public Slider sfxslide;
    public Slider musicslide;

    public Toggle bloomslide;
    public Toggle shakeslide;

    public Toggle tutorialslide;


    private void Start()
    {
        float master = PlayerPrefs.GetFloat("mastervolume", 1);
        mixer.SetFloat("mastervolume", Mathf.Log10(master) * 20);

        mastlside.value = PlayerPrefs.GetFloat("Master", 1);
        sfxslide.value = PlayerPrefs.GetFloat("Music", 1);
        musicslide.value = PlayerPrefs.GetFloat("SFX", 1);

        int v = PlayerPrefs.GetInt("bloom", 1);
        if (v == 1)
        {
            bloomslide.isOn = true;
        }
        else
        {
            bloomslide.isOn = false;
        }

        v = PlayerPrefs.GetInt("shake", 1);
        if (v == 1)
        {
            shakeslide.isOn = true;
        }
        else
        {
            shakeslide.isOn = false;
        }

        v = PlayerPrefs.GetInt("tutorial", 0);
        if (v == 1)
        {
            tutorialslide.isOn = true;
        }
        else
        {
            tutorialslide.isOn = false;
        }
    }


    







    public void back()
    {
        click.Play();
        SceneManager.LoadScene(0);
    }

  
    


    public void master(float volume)
    {
        mixer.SetFloat("mastervolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("Master", volume);
        PlayerPrefs.Save();
    }
    public void music(float volume)
    {
        mixer.SetFloat("musicvolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("Music", volume);
        PlayerPrefs.Save();
    }
    public void SFX(float volume)
    {
        mixer.SetFloat("sfxvolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("SFX", volume);
        PlayerPrefs.Save();
    }
    public void blom(bool value)
    {

        Toggle.Play();
        PlayerPrefs.SetInt("bloom", value ? 1 : 0);
        PlayerPrefs.Save();
    }
    public void shake(bool value)
    {
        Toggle.Play();
        PlayerPrefs.SetInt("shake", value ? 1 : 0);
    }
    private void Update()
    {
        
    }
    public void tutorial(bool value)
    {
        Toggle.Play();
        PlayerPrefs.SetInt("tutorial", value ? 1 : 0);
    }
}