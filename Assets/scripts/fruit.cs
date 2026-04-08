
using UnityEngine;
using UnityEngine.UI;


public class Fruit : MonoBehaviour
{
    
    private void Update()
    {
        transform.Rotate(0, 90 * Time.deltaTime, 0);
        transform.position += Vector3.up * Mathf.Sin(Time.time * 4f) * 0.002f;
        
    }
    


}
