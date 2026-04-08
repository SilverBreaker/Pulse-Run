
using UnityEngine;
using UnityEngine.UI;

public class score : MonoBehaviour
{
    public Text s;
   

    
    void Update()
    {

        s.text += Time.deltaTime;
    }
}
