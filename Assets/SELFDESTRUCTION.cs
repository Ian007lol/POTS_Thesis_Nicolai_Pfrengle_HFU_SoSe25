using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SELFDESTRUCTION : MonoBehaviour
{
    private bool playerInRange = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(playerInRange && Input.GetKeyDown(KeyCode.JoystickButton2))
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collider){
    
    if(collider.tag == "Player")
    playerInRange = true;
    
    }
    private void OnTriggerExit2D(Collider2D collider){
    
    if(collider.tag == "Player")
    playerInRange = false;
    
    }
}
