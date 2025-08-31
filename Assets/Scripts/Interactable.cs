using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    public GameObject damageParent;
    public GameObject enemy;
    public MoraleSystem morale;

    [SerializeField]
    private TextMeshProUGUI interactText;

    private bool isInRange;

    void Start()
    {
        if (interactText != null)
        {
            interactText.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" && !isInRange)
        {
            isInRange = true;

            if (interactText != null)
            {
                interactText.gameObject.SetActive(true);    //Activate the Text if in Range
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" && isInRange)
        {
            isInRange = false;

            if (interactText != null)
            {
                interactText.gameObject.SetActive(false);   //Deactivate the Text if out of Range
            }
        }
    }

    void Update()
    {
        if (isInRange)  //If we are in Range
        {
            if (Input.GetKeyDown(KeyCode.E)) //If [E] is pressed
            {
                morale.Interaction(false);   //Give negative morale (because E is for attack)
                Destroy(enemy);    //Kill the enemy
            }

            if (Input.GetKeyDown(KeyCode.Q)) //If [Q] is pressed
            {
                morale.Interaction(true);   //Give positive morale (because Q is for heal)
                gameObject.GetComponentInParent<SpriteRenderer>().color = Color.green;  //Turn the object green to show that its been healed

                if (interactText != null)
                {
                    interactText.gameObject.SetActive(false);   //Deactivate the Text
                }

                damageParent.SetActive(false);  //Deactivate the damage parent so that it doesnt do damage anymore
                enabled = false;    //Deactivate this script because the healed object cant be interacted with anymore
            }
        }
    }
}
