using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class spawner : MonoBehaviour
{
    public GameObject fruit;
    Vector3 pos,pos1;
    public GameObject cash;
    int x;
    int y;
    int decision;
    public GameObject p;
    GameObject vf;

    public GameObject ob1;
    public GameObject ob2;


    public GameObject en1;
    public GameObject en2;
    public GameObject en3;
    //public GameObject enpeffect;
    float time = 0;
    float spawntime = 2;

    int val = 0;
    private void Start()
    {
        val = PlayerPrefs.GetInt("HighScore", 0);
        
        StartCoroutine(firstspawn());
    }

    public void spawn()
    {
        while(time < spawntime){ time += Time.deltaTime; }

        if (time >= spawntime && GameObject.FindGameObjectsWithTag("fruit").Length < 2)
        {
            time = 0;
            
            x = Random.Range(-23, 23);
            y = Random.Range(-31, 31);
            pos = GetSafeSpawnPosition(-23, 23, -31, 31);
            pos.y = 1f;
           
            
                Instantiate(fruit, pos, Quaternion.identity);
                vf = Instantiate(p, pos, Quaternion.identity);
                Destroy(vf, 1.5f);
            




        }
    }



    public void spawnbonus()
    {
        if(val >= 500 && GameObject.FindGameObjectsWithTag("bonus").Length == 0)
        {
            x = Random.Range(-23, 23);
            y = Random.Range(-31, 31);
            pos = GetSafeSpawnPosition(-23, 23, -31, 31);
            pos.y = 1f;


            Instantiate(cash, pos, Quaternion.identity);
            vf = Instantiate(p, pos, Quaternion.identity);
            Destroy(vf, 1.5f);
        }
       
    }





    public void spawnob()
    {
        x = Random.Range(-17, 17);
        y = Random.Range(-6, 31);
        pos1 = GetSafeSpawnPosition(-17, 17, -31, 31);
        pos1.y = 1f;
        Instantiate(ob1, pos1, Quaternion.identity);

        int dec = Random.Range(1, 3);
        if(dec >= 2)
        {
            

            x = Random.Range(-17, 17);
            y = Random.Range(-28, 5);
            pos1 = GetSafeSpawnPosition(-17, 17, -31, 31);
            pos1.y = 1f;

            Instantiate(ob2, pos1, Quaternion.identity);
        }
        

       


    }




    Vector3 GetSafeSpawnPosition(int x1, int x2,int y1,int y2)
    {
        Vector3 randomPos = new Vector3(
                Random.Range(x1, x2),
                1,
                Random.Range(y1, y2)
            ); ;
        for (int i = 0; i < 50000; i++) 
        {
               randomPos = new Vector3(
                Random.Range(x1, x2),
                1f,
                Random.Range(y1, y2)
            );

            if (Physics.CheckSphere(randomPos, 3f))
                continue;

            // check distance from player
            if (Vector3.Distance(randomPos, p.transform.position) < 6f)
                continue;

            return randomPos;
        }

        return randomPos;// fallback
    }
    public void spawnen1()
    {
       pos1 = GetSafeSpawnPosition(-23,23,-31,31);
        
        en1.transform.position = pos1;
        en1.SetActive(true);
       // vf = Instantiate(enpeffect, pos1, Quaternion.identity);
        //Destroy(vf, 1.5f);
    }
    public void spawnen2()
    {
        pos1 = GetSafeSpawnPosition(-23, 23, -31, 31);
        en2.transform.position = pos1;
        en2.SetActive(true);    
       // vf = Instantiate(enpeffect, pos1, Quaternion.identity);
        //Destroy(vf, 1.5f);
    }
    public void spawnen3()
    {
        pos1= GetSafeSpawnPosition(-23, 23, -31, 31);
       en3.transform.position = pos1;
        en3.SetActive(true);
       // vf = Instantiate(enpeffect, pos1, Quaternion.identity);
       // Destroy(vf, 1.5f);
 
    
    }


    IEnumerator firstspawn()
    {
        yield return new WaitForSeconds(20f);
        spawnbonus();
    }
}
