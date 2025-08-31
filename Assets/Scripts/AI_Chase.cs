using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine;

public class AI_Chase : MonoBehaviour
{
    public GameObject player;
    public float baseSpeed;
    public float chaseRange;        // Range within which the enemy chases the player
    public bool isKano = false;
    public float kanoMaxSpeed;      // Maximum speed for Kano
    public float kanoMinDistance;  // Minimum distance between Kano and the player
    private bool m_FacingRight = true;
    private float distance;
    private float radius;
    public Rigidbody2D rigid2D;
    private bool canChase = true;
    
    [SerializeField]private Flipper flipper;


    // Add a reference to the current stun coroutine
    private Coroutine stunCoroutine;

    void Start()
    {
        radius = GetComponentInParent<BoxCollider2D>().size.x;
    }

    void FixedUpdate()
    {
        // Flip the sprite based on movement direction
        if (rigid2D.velocity.x > 0 && !m_FacingRight)
        {
            Flip();
            if(flipper != null)
            flipper.FlipText();
        }
        else if (rigid2D.velocity.x < 0 && m_FacingRight)
        {
            Flip();
            if(flipper != null)
            flipper.FlipText();
        }

        if (canChase)
        {
            
            distance = Vector2.Distance(transform.position, player.transform.position);
            Vector2 direction = (player.transform.position - transform.position).normalized;

            if ((radius + 0.1f) <= distance && distance <= chaseRange && !isKano) // For normal enemy
            {
                Vector2 targetVelocity = direction * baseSpeed;
                Vector2 velocityChange = targetVelocity - rigid2D.velocity;
                rigid2D.AddForce(velocityChange, ForceMode2D.Force);
            }
            else if (isKano && kanoMinDistance <= distance) // For Kano
            {
                float adjustedSpeed = Mathf.Lerp(baseSpeed, kanoMaxSpeed, (distance - kanoMinDistance) / distance);
                Vector2 targetVelocity = direction * adjustedSpeed;
                Vector2 velocityChange = targetVelocity - rigid2D.velocity;
                rigid2D.AddForce(velocityChange, ForceMode2D.Force);
            }
            else
            {
                // Gradually reduce velocity to stop naturally
            }
        }
        else
        {
            
        }
    }

    private void Flip()
    {
        // Switch the way the player is labelled as facing
        m_FacingRight = !m_FacingRight;

        // Multiply the player's x local scale by -1
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }

    public bool isPlayerFacingRight()
    {
        return m_FacingRight;
    }

    public void SetCanChase(bool setCanChase)
    {
        canChase = setCanChase;
    }

    // Method to stop the current stun (if any) and start a new one
    public void ApplyStun(float stunDuration)
    {
        // Stop any currently running stun coroutine
        if (stunCoroutine != null)
        {
            StopCoroutine(stunCoroutine);
        }

        // Start a new stun coroutine with the new stun duration
        stunCoroutine = StartCoroutine(StunCoroutine(stunDuration));
    }

    // Coroutine to handle stun logic
    private IEnumerator StunCoroutine(float stunDuration)
    {
        SetCanChase(false); // Stop the enemy from chasing

        yield return new WaitForSeconds(stunDuration); // Wait for the stun duration

        SetCanChase(true); // Allow the enemy to chase again
    }
}

