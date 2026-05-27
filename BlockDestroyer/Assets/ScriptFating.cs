using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptFating : MonoBehaviour
{
    public CanvasGroup myFatPanel;
    public float fatduration;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(FadeIn());
    }


    IEnumerator FadeIn()
    {
        float time = 0f;
        myFatPanel.alpha = 1f;
       while (time < fatduration)
       
        

        {
            time += Time.deltaTime;
            float t = time / fatduration;
            myFatPanel.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
          
        }
        myFatPanel.alpha = 0f;
        gameObject.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
