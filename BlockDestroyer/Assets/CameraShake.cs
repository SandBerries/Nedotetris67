using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraShake : MonoBehaviour
{   public static CameraShake instance;
    private Vector3 originalPos;
    private void Awake()
    {
        instance = this;
    }
    void Start()
    {
        originalPos = transform.position;
    }

    public void Shake(float duration, float strenght)
    {
        StartCoroutine(ShakeRoutine(duration, strenght));
        
    }



    IEnumerator ShakeRoutine(float duration, float strenght)
    {
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float offsetX=Random.Range(-1f, 1f);
            float offsetY = Random.Range(-1f, 1f);
            transform.position = originalPos + new Vector3(offsetX, offsetY);
            yield return null;
        }
    }
    void Update()
    {
        
    }
}
