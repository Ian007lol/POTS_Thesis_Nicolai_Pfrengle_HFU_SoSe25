using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth;
    public TextMeshPro healthNumberEnemy;
    public GameObject Enemy;
    bool isIframe = false;
    private int health;
    public Rigidbody2D rb2d;
    public AI_Chase chase;

    void Start()
    {
        health = maxHealth;
        UpdateHealthNumber();
    }

    public void TakeDamage(int damage)
    {
        if(!isIframe){
        health -= damage;
        UpdateHealthNumber();

        if (health <= 0)
        {
            Enemy.SetActive(false);
        }
        }
    }
    public void TakeKnockback(Vector2 knockback)
    {
        
        //rb2d.AddForce(knockback, ForceMode2D.Impulse);

        if(knockback != Vector2.zero)
        rb2d.velocity = knockback;
        //Debug.Log(knockback);
       
    }
    public void SetIframe(bool IframeBool){
    isIframe = IframeBool;
    }
    public bool GetIframe(){
    return isIframe;
    }

    public void UpdateHealthNumber()
    {
        healthNumberEnemy.text = health.ToString();
    }





}
