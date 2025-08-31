using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth;
    public TextMeshProUGUI healthNumber;
    public GameObject Tamashi;

    private int health;

    void Start()
    {
        health = maxHealth;
        UpdateHealthNumber();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        UpdateHealthNumber();

        if (health <= 0)
        {
            //Tamashi.SetActive(false);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void UpdateHealthNumber()
    {
        healthNumber.text = "Health: " + health.ToString();
    }
}
