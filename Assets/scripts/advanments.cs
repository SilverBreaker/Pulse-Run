using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class advanments : MonoBehaviour
{
    public Slider sl;

    public GameObject O100;
    public GameObject O100ad;

    public GameObject O250;
    public GameObject O250ad;

    public GameObject O500;
    public GameObject O500ad;

    public GameObject O750;
    public GameObject O750ad;

    public GameObject O1000;
    public GameObject O1000ad;


    public AudioSource click;


    public GameObject popup100;
    public GameObject popup250;
    public GameObject popup500;
    public GameObject popup750;
    public GameObject popup1000;

    public GameObject backmenu;
    public GameObject backachieve;

    public GameObject player;
    public GameObject fill;

    private void Start()
    {
        int hsc = PlayerPrefs.GetInt("HighScore", 0);
        sl.value = hsc;
        O100.SetActive(true);
        O100ad.SetActive(true);
        O250.SetActive(true);
        O250ad.SetActive(true);
        O500.SetActive(true);
        O500ad.SetActive(true);
        O750.SetActive(true);
        O750ad.SetActive(true);
        O1000.SetActive(true);
        O1000ad.SetActive(true);
    }

    private void Update()
    {
        
        if(sl.value >= 100)
        {
            O100.SetActive(false);
            O100ad.SetActive(false);
        }
        if (sl.value >= 250) {
            O250.SetActive(false);
            O250ad.SetActive(false);
        
        }
        if(sl.value >= 500)
        {
            O500.SetActive(false);
            O500ad.SetActive(false);
        }
        if(sl.value >= 750)
        {
            O750.SetActive(false);
            O750ad.SetActive(false);
        }
        if(sl.value >= 1000)
        {
            O1000.SetActive(false);
            O1000ad.SetActive(false);
        }



        

       


    }
    public void back()
    {
        click.Play();
        SceneManager.LoadScene(0);
    }


    public void O100th()
    {
        click.Play();
        popup100.SetActive(true);
        backmenu.SetActive(false);
        backachieve.SetActive(true);
    }
    public void O250th()
    {
        click.Play();
        popup250.SetActive(true);
        backmenu.SetActive(false);
        backachieve.SetActive(true);
    }
    public void O500th()
    {
        click.Play();
        popup500.SetActive(true);
        backmenu.SetActive(false);
        backachieve.SetActive(true);
    }
    public void O750th()
    {
        click.Play();
        popup750.SetActive(true);
        backmenu.SetActive(false);
        backachieve.SetActive(true);
    }
    public void O1000th()
    {
        click.Play();
        popup1000.SetActive(true);
        backmenu.SetActive(false);
        backachieve.SetActive(true);
    }

    public void backach()
    {
        click.Play();
        popup100.SetActive(false);
        popup250.SetActive(false) ;
        popup500.SetActive(false);
        popup750.SetActive(false);
        popup1000.SetActive(false);

        backmenu.SetActive(true);
        backachieve.SetActive(false);

    }
}
