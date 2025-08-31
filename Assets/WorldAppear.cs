using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldAppear : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    // This method is called when another collider enters the trigger collider attached to this GameObject
   private void OnTriggerEnter2D(Collider2D other)
    {
        
    //Debug.Log("Collider entered: " + other.name + ", Tag: " + other.tag); // Show object name and tag

    if (other.CompareTag("Enviroment")) // Check for the specific "Tree" tag
    {
        // Try to get the TreeScript component attached to the object
        AufbauShader aufbauShader = other.GetComponent<AufbauShader>();

        if (aufbauShader != null) // Check if the script is found
        {
            aufbauShader.enabled = true; // Enable the script on the other object
            //Debug.Log("AufbauShader activated on: " + other.name);
        }
        else
        {
            //Debug.LogWarning("AufbauShader not found on the object!");
        }
    }
    }

 
}
