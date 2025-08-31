using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        Debug.Log("PLAY!");
        SceneManager.LoadScene("Tutorial_Level");
        Debug.Log("DOPPLE PLAY");
    }

    public void QuitGame()
    {
        Debug.Log("QUIT!");
        Application.Quit();
    }
}
