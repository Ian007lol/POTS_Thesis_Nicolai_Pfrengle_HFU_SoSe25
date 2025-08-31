using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeScale : MonoBehaviour
{
    public float timeMultiplier = 1;
    public string level_name = "";
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Time.timeScale = timeMultiplier;

        if(Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.JoystickButton7))
        {
        Debug.Log("Loading " + level_name);
        SceneManager.LoadScene("Menu_Scene");
        
        }
    }
}
