using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.InferenceEngine.Tokenization;
using Unity.Mathematics;
using Unity.VisualScripting;

using UnityEngine.UI;
using Newtonsoft.Json.Bson;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Audio;
using static UnityEngine.Rendering.DebugUI;

public class mainmenu: MonoBehaviour
{
    public Animation playanim;
    public AudioSource playerwhoosh;
    public AudioSource click;
    public TMP_Text HS;

    public Volume GV;
    private Bloom bloom;


    public AudioMixer mixer;


    public GameObject norank;
    public GameObject O100;
    public GameObject O250;
    public GameObject O500;
    public GameObject O750;
    public GameObject O1000;




    int rank = 0;

    private void Start()
    {
       GV.profile.TryGet(out bloom);
        int val = PlayerPrefs.GetInt("bloom", 0);
        if (val == 1)
        {
            bloom.active = true;
        }
        else
        {
            bloom.active = false;
        }

        float master = PlayerPrefs.GetFloat("mastervolume", 1);
        mixer.SetFloat("mastervolume", Mathf.Log10(master) * 20);


        


        HS.text = PlayerPrefs.GetInt("HighScore", 0).ToString();

        rank = PlayerPrefs.GetInt("HighScore", 0);
    }
    
    
    public void play()
    {
        click.Play();
        playanim.Play();
        StartCoroutine(playstart());
       
    }
    IEnumerator playstart()
    {
        yield return new WaitForSeconds(1f);
        playerwhoosh.Play();
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene(2);
    }
    public void setting()
    {
        click.Play();
        SceneManager.LoadScene(1);
    }
    public void QuitGame()
    {
        click.Play();
        Application.Quit();
    }
    private void Update()
    {

        
        if (rank <100 ) { 
          norank.SetActive(true); 
          O100.SetActive(false);
            O250.SetActive(false);
            O500.SetActive(false);
            O750.SetActive(false);
            O1000.SetActive(false);
        
        }
        if(rank >= 100 && rank < 250)
        {
            norank.SetActive(false);
            O100.SetActive(true);
            O250.SetActive(false);
            O500.SetActive(false);
            O750.SetActive(false);
            O1000.SetActive(false);
        }
        if (rank >= 250 && rank < 500)
        {
            norank.SetActive(false);
            O100.SetActive(false);
            O250.SetActive(true);
            O500.SetActive(false);
            O750.SetActive(false);
            O1000.SetActive(false);
        }
        if (rank >= 500 && rank < 750)
        {
            norank.SetActive(false);
            O100.SetActive(false);
            O250.SetActive(false);
            O500.SetActive(true);
            O750.SetActive(false);
            O1000.SetActive(false);
        }
        if (rank >= 750 && rank < 1000)
        {
            norank.SetActive(false);
            O100.SetActive(false);
            O250.SetActive(false);
            O500.SetActive(false);
            O750.SetActive(true);
            O1000.SetActive(false);
        }
        if (rank >= 1000)
        {
            norank.SetActive(false);
            O100.SetActive(false);
            O250.SetActive(false);
            O500.SetActive(false);
            O750.SetActive(false);
            O1000.SetActive(true);
        }

    }
    public void advancement()
    {
        SceneManager.LoadScene(3);
    }
}