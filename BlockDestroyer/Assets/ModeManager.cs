using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ModeManager : MonoBehaviour
{

    public void HardMode()
    {
        PlayerPrefs.SetFloat("fallTime", 1.1f);
        PlayerPrefs.SetFloat("FastfallTime", 1.1f);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);
    }

    public void EasyMode()
    {
        PlayerPrefs.SetFloat("fallTime", 2.1f);
        PlayerPrefs.SetFloat("FastfallTime", 1.1f);
        PlayerPrefs.Save();
        SceneManager.LoadScene(1);
    }



}
