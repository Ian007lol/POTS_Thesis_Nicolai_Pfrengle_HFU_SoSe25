using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class Footsteps_play : MonoBehaviour
{
    public GameObject footstep;

    // Start is called before the first frame update
    void Start()
    {
        footstep.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {   
        if (DialogueManager.GetInstance() != null)
        {
            if (DialogueManager.GetInstance().dialogueIsPlaying){
            StopFootsteps();
          
            }
                
            else
            {
                  if(Input.GetAxis("Horizontal")!=0)
        {
            footsteps();
        }

        else
        {
            StopFootsteps();
        }
            }
        }
      

        

    }

    void footsteps()
    {
        footstep.SetActive(true);
    }

    void StopFootsteps()
    {
        footstep.SetActive(false);
    }
}