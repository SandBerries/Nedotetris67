using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class IAmSmart : MonoBehaviour
{
    public GameObject mypanel;
    // Start is called before the first frame update
    void Start()
    {
        mypanel.SetActive(false);
        Time.timeScale = 1f;
    }


    public void OpenPanel()
    {
        mypanel.SetActive (true);
        Time.timeScale = 0f;
    }

    public void Return()
    {
        mypanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    public void RestartLevel()
    {
        SceneManager.LoadScene(1);
    }


    public void ReturnToMenu()
    {
        SceneManager.LoadScene(0);
    }
}
