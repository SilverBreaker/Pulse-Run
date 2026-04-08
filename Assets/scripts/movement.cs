using System.Collections;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class movement : MonoBehaviour
{
    //player rb
    public Rigidbody rb;

    //testspeed
    public float speed;

    public enemy en1,en2,en3;
    Vector3 moveDir = Vector3.zero;

    //enemy rigidbody
    public Rigidbody rb1, rb2, rb3;
    public TMP_Text score;
    public TMP_Text scoretext;
    public spawner s;
    int scoremulty = 1;
    int combos = 0;
    public GameObject doublescoreText;
    public GameObject fourtimescore;
    public GameObject eighttimesscore;

    //enemy tranforms
    public Transform t1, t2, t3;
    public CameraShake cs;

    //for score pop
    Vector3 org1;
    Vector3 org2, corg1, corg2;


    bool canmove = true;

    public AudioSource source; // fruit collection sound
    public AudioSource move;   // player movement sound
    public AudioSource hit;
    public AudioSource bonussound;

    float ogspeed; // to decrease speed after player got hit

    bool canhit = true; // to prevent hitting twice


    public int health = 3; // for death indication
    public int fruitcollect = 0;
    public GameObject deathscreen;

    
    public Material m;
    bool isBlinking = false;


    public Volume GV;
    private Bloom bloom;

    public AudioMixer mixer;

    float lastTapTime = 0f;
    float doubleTapTime = 0.3f;

    bool isDashing = false;

    public float normalSpeed = 5f;

    float dashCooldown = 2f;
    float lastDashTime = -10f;
    public Camera cam;
    


    public GameObject dashindicator;


    public GameObject tutorialtext;


    public TMP_Text combo;
    public TMP_Text combotext;
    public GameObject comb;

    

    int val = 0;

    public bool timedisabled = true;
    public GameObject timeobject;

    public ParticleSystem enpar1;

    ParticleSystem v1;
    ParticleSystem v2;
    ParticleSystem v3;


    public AudioSource shieldsound;
    public AudioSource shockwave;
    public AudioSource sparks;



    private void Start()
    {
        Input.multiTouchEnabled = false;
        Application.targetFrameRate = 120;

        timedisabled = true;
        timeobject.SetActive(false);

        org1 = score.transform.localScale;
        org2 = scoretext.transform.localScale;
        corg1 = combo.transform.localScale;
        corg2 = combotext.transform.localScale;


        ogspeed = speed;
        s.spawnob();
       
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

        int val1 = PlayerPrefs.GetInt("tutorial", 0);

        if (val1 == 1)
        {
            StartCoroutine(tutorial());
        }

        val = PlayerPrefs.GetInt("HighScore", 0);

       
    }




    Vector2 startTouchPos;
    Vector2 endTouchPos;


    float minSwipeDistance = 38f;

    public int sc=0;
    int totalcollected = 0;
    bool dontspawn = false;
    bool stunn = false;
    void Update()
    {
        


        if (!canmove) return;
        /*float time;
        time = Time.time;
        if(time > dashCooldown)
        {
            dashindicator.SetActive(true);
        }*/

#if UNITY_EDITOR || UNITY_STANDALONE
        // Keyboard support for PC testing
        if (Input.GetKeyDown(KeyCode.W)) { moveDir = Vector3.forward; move.Play(); }
        if (Input.GetKeyDown(KeyCode.S)) { moveDir = Vector3.back; move.Play(); }
        if (Input.GetKeyDown(KeyCode.A)) { moveDir = Vector3.left; move.Play(); }
        if (Input.GetKeyDown(KeyCode.D)) { moveDir = Vector3.right; move.Play(); }

        if (timedisabled == false &&Input.GetKeyDown(KeyCode.Space) )
        {
            
                timedisabled = true;
                timeobject.SetActive(false);
            shockwave.Play();
            sparks.Play();
                Vector3 dir1 = (transform.position - t1.position).normalized;
                Vector3 dir2 = (transform.position - t2.position).normalized;
                Vector3 dir3 = (transform.position - t3.position).normalized;


                StartCoroutine(knock(rb1, rb1.GetComponent<enemy>(), -dir1, 900));
                StartCoroutine(knock(rb2, rb2.GetComponent<enemy>(), -dir2, 900));
                StartCoroutine(knock(rb3, rb3.GetComponent<enemy>(), -dir3, 900));
                StartCoroutine(cs.Shake(0.2f, 1.6f));


                en1.adder = -2;
                en2.adder = -2;
                en3.adder = -2;
            en1.canMove = false;
            en2.canMove = false;
            en3.canMove = false;

            stunn = true;
            if (rb1.gameObject.activeInHierarchy)
            {
                v1 = Instantiate(enpar1, t1.position, Quaternion.identity);
            }
            if (rb2.gameObject.activeInHierarchy)
            {
                v2= Instantiate(enpar1, t2.position, Quaternion.identity);
            }
            if (rb3.gameObject.activeInHierarchy)
            {
                v3 = Instantiate(enpar1, t3.position, Quaternion.identity);
            }
            


            StartCoroutine(stunned());
            
            


        }
#endif

        // Mobile swipe
        if (Input.touchCount >= 1)
        {
            Touch touch = Input.GetTouch(0);


            if (touch.phase == TouchPhase.Began)

            {
                startTouchPos = touch.position;
                if (Time.time - lastTapTime < doubleTapTime && timedisabled == false)
                {


                    timedisabled = true;
                    timeobject.SetActive(false);
                    sparks.Play();
                    Vector3 dir1 = (transform.position - t1.position).normalized;
                    Vector3 dir2 = (transform.position - t2.position).normalized;
                    Vector3 dir3 = (transform.position - t3.position).normalized;


                    StartCoroutine(knock(rb1, rb1.GetComponent<enemy>(), -dir1, 900));
                    StartCoroutine(knock(rb2, rb2.GetComponent<enemy>(), -dir2, 900));
                    StartCoroutine(knock(rb3, rb3.GetComponent<enemy>(), -dir3, 900));
                    StartCoroutine(cs.Shake(0.2f, 1.6f));


                    en1.adder = -2;
                    en2.adder = -2;
                    en3.adder = -2;

                    stunn = true;

                    en1.canMove = false;
                    en2.canMove = false;
                    en3.canMove = false;
                    if (rb1.gameObject.activeInHierarchy)
                    {
                        v1 = Instantiate(enpar1, t1.position, Quaternion.identity);
                        StartCoroutine(stunned());
                    }
                    if (rb2.gameObject.activeInHierarchy)
                    {
                        v2 = Instantiate(enpar1, t2.position, Quaternion.identity);
                        StartCoroutine(stunned());
                    }
                    if (rb3.gameObject.activeInHierarchy)
                    {
                        v3 = Instantiate(enpar1, t3.position, Quaternion.identity);

                        StartCoroutine(stunned());
                    }
                }
            
            }

            if (touch.phase == TouchPhase.Moved)
            {
                Vector2 swipe = touch.position - startTouchPos;

                if (swipe.magnitude > minSwipeDistance)
                {
                    Vector3 newDir;
                    if (Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                    {
                        newDir = swipe.x > 0 ? Vector3.right : Vector3.left;
                        
                    }
                    else
                    {
                        newDir = swipe.y > 0 ? Vector3.forward : Vector3.back;
                       
                    }

                    if (newDir != moveDir)
                    {
                        moveDir = newDir;
                        move.Play();
                    }
                    startTouchPos = touch.position;

                }
            }
        }

        if(totalcollected == 4 && !dontspawn)
        {
            s.spawnen1();
            totalcollected += 1;
        }
        if (totalcollected == 13 && !dontspawn)
        {
            s.spawnen2();
            totalcollected += 1;
        }
        if (totalcollected ==  21&& !dontspawn)
        {
            s.spawnen3();
            
            dontspawn = true;
        }



        if(v1 != null && t1.gameObject.activeInHierarchy) { v1.transform.position = t1.position; }
        if (v2 != null&& t2.gameObject.activeInHierarchy) { v2.transform.position = t2.position; }
        if (v3 != null && t3.gameObject.activeInHierarchy) { v3.transform.position = t3.position; }




        if (fruitcollect == 5)
        {
            if(val >= 750)
            {
                if (health < 5)
                {
                    health += 1;


                }
            }
            else if(val >=250 && val < 750)
            {
                if (health < 4)
                {
                    health += 1;


                }
            }
            else
            {
                if (health < 3)
                {
                    health += 1;


                }
            }
           
            fruitcollect = 0;
        }
        if (health == 3)
        {
            
            isBlinking = false;
            setemission(40f);
        }
        else if (health == 2)
        {
          
            isBlinking = false;
            setemission(20f);

                
        }
        else if (health == 1 && !isBlinking)
        {
            StartCoroutine(blinking());
        }


       /* if (moveDir == Vector3.right)
        {
            dashindicator.transform.localPosition = new Vector3(1.3f, 0, 0);
        }
        if(moveDir == Vector3.left)
        {
            dashindicator.transform.localPosition = new Vector3(-1.3f, 0, 0);
        }
        if (moveDir == Vector3.forward)
        {
            dashindicator.transform.localPosition = new Vector3(0, 0, 1.3f);
        }
        if(moveDir ==  Vector3.back)
        {
            dashindicator.transform.localPosition = new Vector3(0, 0, -1.3f);
        }*/

        








    }








    void FixedUpdate()
    {
        if (canmove)
        {
            rb.linearVelocity = moveDir * speed;
            
        }
        doublescoreText.transform.localScale += new Vector3(1, 1, 1);
        doublescoreText.transform.localScale -= new Vector3(1, 1, 1);

        if (combos < 5)
        {
            scoremulty = 1;
            fourtimescore.SetActive(false);
            doublescoreText.SetActive(false);
            eighttimesscore.SetActive(false);
            comb.SetActive(false);
        }

    }

    //this is for shield's additonal knockback
    public int kbadditional = 0;
    public bool shield_disabled = true;
    public crossandadvancements c;





    //fruit collection and scores etc

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "fruit")
        {
            combos += 1;
            combo.text = combos.ToString();
            source.Play();

            en1.adder += 1; en2.adder += 1; en3.adder += 1;
            fruitcollect += 1;
            totalcollected += 1;
            
            Vector3 dir1 = (transform.position - t1.position).normalized;
            Vector3 dir2 = (transform.position - t2.position).normalized;
            Vector3 dir3 = (transform.position - t3.position).normalized;

            

            StartCoroutine(knock(rb1, rb1.GetComponent<enemy>(), -dir1,30 + kbadditional));
            StartCoroutine(knock(rb2, rb2.GetComponent<enemy>(), -dir2,30 + kbadditional));
            StartCoroutine(knock(rb3, rb3.GetComponent<enemy>(), -dir3,30 + kbadditional));
            StartCoroutine(cs.Shake(0.1f, 0.8f));


            

            if(combos >= 5)
            {
                scoremulty = 2;
                doublescoreText.SetActive(true);
                fourtimescore.SetActive(false);
                eighttimesscore.SetActive(false);
                comb.SetActive(true);

            }
            if (combos >=10)
            {
                scoremulty = 4;
                fourtimescore.SetActive(true);
                doublescoreText.SetActive(false);
                eighttimesscore.SetActive(false);
                comb.SetActive(true);

            }
            if(combos >= 14)
            {
                scoremulty = 8;
                fourtimescore.SetActive(false);
                doublescoreText.SetActive(false);
                eighttimesscore.SetActive(true);
                comb.SetActive(true);

            }

          


           

            sc += 1 * scoremulty;

            score.text = sc.ToString();
            StartCoroutine(PopRoutine());

            
            

            s.spawn();
            Destroy(collision.gameObject);

        }




        if(collision.gameObject.tag == "bonus")
        {
            sc += 16;
            score.text = sc.ToString();
            StartCoroutine(PopRoutine());


            bonussound.Play();




            Destroy(collision.gameObject);
            StartCoroutine(bonus());
        }










        //enemy collision , health etc
        if (collision.gameObject.tag == "enemy" && canhit)
        {

            
            hit.Play();
            combos = 0;

            if (!shield_disabled)
            {
                shieldsound.Play();
               shield_disabled = true;
                c.shield.SetActive(false);

            }
            else
            {
               
                health -= 1;
            }



            if (health <= 0)
            {
                deathscreen.SetActive(true);
            }

            en1.adder = 0;
            en2.adder = 0;
            en3.adder = 0;
            
            doublescoreText.SetActive(false);



            Vector3 dir = transform.position - collision.transform.position;
            StartCoroutine( playerknock(rb, dir,collision.transform));
            Vector3 dir1 = (transform.position - t1.position).normalized;
            Vector3 dir2 = (transform.position - t2.position).normalized;
            Vector3 dir3 = (transform.position - t3.position).normalized;



            StartCoroutine(knock(rb1, rb1.GetComponent<enemy>(), -dir1, 24f));
            StartCoroutine(knock(rb2, rb2.GetComponent<enemy>(), -dir2, 24f));
            StartCoroutine(knock(rb3, rb3.GetComponent<enemy>(), -dir3, 24f));
            StartCoroutine(cs.Shake(0.1f, 0.8f));
        }
    }



    void setemission(float intensity)
    {
        Color c = Color.cyan;
        m.SetColor("_EmissionColor", c * intensity);
    }




    IEnumerator PopRoutine()
    {
        scoretext.transform.localScale = new Vector3(1, org2.y * 1.5f, 0f);
        score.transform.localScale = new Vector3(1, org1.y * 1.5f, 0f);

        combotext.transform.localScale = new Vector3(1, corg2.y * 1.5f, 0f);
        combo.transform.localScale = new Vector3(1, corg1.y * 1.5f, 0f);




        yield return new WaitForSeconds(0.25f);

        combo.transform.localScale = corg1;
        combotext.transform.localScale = corg2;

        score.transform.localScale = org1;
        scoretext.transform.localScale = org2;
    }






    IEnumerator knock(Rigidbody en, enemy ensc, Vector3 dir, float mf)
    {
        ensc.canMove = false;
        en.linearVelocity = Vector3.zero;
        

        float minForce = 6f;
        
        float maxDistance = 4f;

        float distance = Vector3.Distance(transform.position, en.position);
        float t = Mathf.Clamp01(distance / maxDistance);
        float force = Mathf.Lerp(mf, minForce, t);

        dir.y = 0.5f;
        dir = dir.normalized;
        en.AddForce(dir * force*3f, ForceMode.Impulse);


        yield return new WaitForSeconds(1.5f);
        en.linearVelocity = Vector3.zero;

        if (!stunn)
        {
            ensc.canMove = true;
        }
        
    }







    IEnumerator playerknock(Rigidbody en, Vector3 dir, Transform col )
    {
        


        float minForce = 6f;
        float maxForce = 20f;
        float maxDistance = 4f;

        float distance = Vector3.Distance(col.position, en.position);
        float t = Mathf.Clamp01(distance / maxDistance);
        float force = Mathf.Lerp(maxForce, minForce, t);

        
        canmove = false;
        speed /= 4;
        canhit = false;

        dir.y = 0.5f;
        dir = dir.normalized;
        en.AddForce(dir * force * 3f, ForceMode.Impulse);
        yield return new WaitForSeconds(0.5f);
        canhit = true;
        yield return new WaitForSeconds(0.75f);
        canmove = true;
        speed = ogspeed;
        





    }








    IEnumerator blinking()
    {
        isBlinking = true;

        while (health == 1)
        {
            setemission(40f);
            yield return new WaitForSeconds(0.12f);

            setemission(10f);
            yield return new WaitForSeconds(0.12f);
        }

        isBlinking = false;
    }

    void LateUpdate()
    {
        ClampInsideArena();
    }

    void ClampInsideArena()
    {
        float minX = -24f;
        float maxX = 24f;
        float minZ = -32f;
        float maxZ = 32f;

        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.z = Mathf.Clamp(pos.z, minZ, maxZ);

        transform.position = pos;
    }

   /* IEnumerator Dash()
    {
        if (isDashing) yield break;
        if (Time.time - lastDashTime < dashCooldown) yield break;

        lastDashTime = Time.time;

        isDashing = true;

        float originalSpeed = speed;
        speed *= 3;
        cam.fieldOfView = 63;
        yield return new WaitForSeconds(0.75f);
        cam.fieldOfView = 60;
        speed = originalSpeed;
        isDashing = false;
    }*/

    IEnumerator tutorial()
    {
        tutorialtext.SetActive(true);
        yield return new WaitForSeconds(3f);
        tutorialtext.SetActive(false);
    }





    IEnumerator bonus()
    {
       
        yield return new WaitForSeconds(30f);
        s.spawnbonus();
    }
    IEnumerator stunned()
    {
        

        yield return new WaitForSeconds(5);

        en1.canMove = true;
        en2.canMove = true;
        en3.canMove = true;




        if (v1 != null)
        {
            Destroy(v1.gameObject);
        }
        if (v2 != null)
        {
            Destroy(v2.gameObject);
        }
        if (v3 != null)
        {
            Destroy(v3.gameObject);
        }
        stunn = false;
        sparks.Stop();
    }

}
