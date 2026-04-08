using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class crossandadvancements : MonoBehaviour
{
    int val = 0;
    public GameObject Fourcross;
    public GameObject Threecross;
    public GameObject Fivecross;

    public movement m;
    

    public GameObject shield;
    public AudioSource power;
    public AudioSource shieldsound;
    public bool startti = true;

   

    
    public Animation anim;

    private void Start()
    {
        val = PlayerPrefs.GetInt("HighScore", 0);



        if (val >= 100 && PlayerPrefs.GetInt("onetime100th", 0) == 0)
        {
            anim.Play();
            PlayerPrefs.SetInt("onetime100th", 1);
        }
        else if(val >= 250 && PlayerPrefs.GetInt("onetime250th", 0) == 0)
        {
            anim.Play();
            PlayerPrefs.SetInt("onetime250th", 1);
        }
        else if(val >= 500 && PlayerPrefs.GetInt("onetime500th", 0) == 0)
        {
            anim.Play();
            PlayerPrefs.SetInt("onetime500th", 1);
        }
        else if(val >= 750 && PlayerPrefs.GetInt("onetime750th", 0) == 0)
        {
            anim.Play();
            PlayerPrefs.SetInt("onetime750th", 1);
        }
        else if (val >= 1000 && PlayerPrefs.GetInt("onetime1000th", 0) == 0)
        {
            anim.Play();
            PlayerPrefs.SetInt("onetime1000th", 1);
        }


















        if (val >= 250 && val < 750)
        {
            m.health += 1;
            Threecross.SetActive(false);
            Fourcross.SetActive(true);
            Fivecross.SetActive(false);
        }
        else if (val >= 750)
        {
            m.health += 2;
            Threecross.SetActive(false);
            Fourcross.SetActive(false);
            Fivecross.SetActive(true);
        }
        else
        {
            Threecross.SetActive(true);
            Fourcross.SetActive(false);
            Fivecross.SetActive(false);
        }
        if(val >= 100)
        {
            StartCoroutine(startshield());
        }
        if (val >= 1000)
        {
            StartCoroutine(starttime());
        }
    }

    float time = 0;
    int onetimedec = 1;
    float timetime = 0;

    void Update()
    {
        if(val >= 1000 && !startti)
        {
            if (m.timedisabled)
            {
                timetime += Time.deltaTime;
            }

            if(timetime >= 40)
            {
                power.Play();
                m.timedisabled = false;
                m.timeobject.SetActive(true);
                timetime = 0;
            }
        }






       if(val >= 100)
        {
            if (m.shield_disabled)
            {
               

                time += Time.deltaTime;
            }
            

            if(time >= 20)
            {
                m.shield_disabled = false;
                shield.SetActive(true);
               
              

                m.kbadditional = 3;
                time = 0;

            }




        }
    }


    IEnumerator startshield()
    {
        yield return new WaitForSeconds(20f);
        shieldsound.Play();
        shield.SetActive(true);
        m.shield_disabled = false;
    }
    IEnumerator starttime()
    {
        yield return new WaitForSeconds(40f);
        power.Play();
        m.timeobject.SetActive(true);
        m.timedisabled = false;
        startti = false;

    }
}
