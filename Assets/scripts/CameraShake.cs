using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    Vector3 originalPos;

    void Awake()
    {
        originalPos = transform.localPosition;
    }

    public IEnumerator Shake(float duration, float strength)
    {
        float elapsed = 0f;
        int shake = PlayerPrefs.GetInt("shake", 0);
        if (shake == 1)
        {
            while (elapsed < duration)
            {
                Vector2 offset = Random.insideUnitCircle * strength;
                transform.localPosition = originalPos + new Vector3(offset.x, 0, offset.y);

                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = originalPos;
        }
    }
}

