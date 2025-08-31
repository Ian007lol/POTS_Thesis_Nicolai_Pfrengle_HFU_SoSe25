using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage;
    public PlayerHealth playerHealth;
    public float attackInterval;

    private float timer;

    private void Start()
    {
        timer = attackInterval;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        
        if (collision.gameObject.CompareTag("Enviroment")) return;
        
        timer += Time.deltaTime;

        if (timer >= attackInterval)
        { //Timer muss �ber dem attackInterval sein, sonst bekommt man die ganze Zeit damage
            
            if (collision.gameObject.CompareTag("Player") && collision.gameObject.name =="Health")
            { //Wenn der Player im Enemy Trigger ist
                //Debug.Log("Hello There");
                timer = 0;
                playerHealth.TakeDamage(damage);
            }
        }
    }
}
