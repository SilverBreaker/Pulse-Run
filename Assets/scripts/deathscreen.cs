using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.InferenceEngine.Tokenization;

using Unity.VisualScripting;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class deathscreen : MonoBehaviour
{
    public GameObject death;
    public movement pspeed;
    public enemy e1speed;
    public enemy e2speed;
    public enemy e3speed;
    public GameObject score;


    public movement p;
    public Text deathscore;

    public music m;
    public AudioSource click;

    public adinter ad;
    bool adLoaded = false;
    // Update is called once per frame
    void Update()
    {
        if (death.active)
        {
            music.instance.PlayMusic(music.instance.deathmusic);
            pspeed.speed = 0f;
            e1speed .speed = 0f;
            e2speed.speed = 0f;
            e3speed .speed = 0f;
            score.SetActive(false);

            deathscore.text = p.sc.ToString();
            int currentscore = PlayerPrefs.GetInt("HighScore", 0);
            if (p.sc > currentscore) 
            {
                PlayerPrefs.SetInt("HighScore", p.sc);
                PlayerPrefs.Save();
               
            }
            if (!adLoaded)
            {
                ad.LoadAd();
                adLoaded = true;
            }

        }
    }
    public void restart()
    {
        click.Play();

        int chance = Random.Range(0, 100);

        if (chance <= 25)
        {
            ad.ShowAd();
            StartCoroutine(RestartAfterDelay());
        }
        else
        {
            RestartGame();
        }
    }

    IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(5f); // wait for ad to start
        RestartGame();
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        death.SetActive(false);
    }






    public void menu()
    {

        click.Play();

        int chance = Random.Range(0, 100);

        if (chance <= 25)
        {
            ad.ShowAd();
            StartCoroutine(mainmenuAfterDelay());
        }
        else
        {
            mainmenu();
        }
    }
    IEnumerator mainmenuAfterDelay()
    {
        yield return new WaitForSeconds(5f); // wait for ad to start
        mainmenu();
    }

    void mainmenu()
    {
        SceneManager.LoadScene(0);
    }
}
