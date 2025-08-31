using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public GameObject player;
    public float idleSpeed;
    public float chaseSpeed;
    public float chaseRange;
    public float idleRange;
    public Rigidbody2D rigid2D;

    public int touchDamage;
    public int chargeDamage;
    public float attackInterval;
    public float chargeSpeed;
    public float chargeRange;
    public float chargeDuration;
    public float chargeCooldown;

    public int maxHealth;
    public TextMeshPro healthNumberEnemy;
    public GameObject Enemy;

    public Sprite charge;
    public Sprite chase;
    public Sprite idle;

    public PlayerHealth playerHealth;
    private float distance;
    private float radius;
    private Vector3 centerPosition;
    private float targetX;
    private bool m_FacingRight = true;

    private float timer;
    private Vector3 chargeTargetPosition;
    private bool isCharging = false;
    private float chargeTimer;
    private float chargeCooldownTimer = 0;
    private bool isRetreating = false;
    private bool isWaiting = false;
    private bool canChase = true;

    private bool isIframe = false;
    private int health;
    private int currentDamage;
    private bool isStuned = false;

    public SpriteRenderer sprite;
    // Add a reference to the current stun coroutine
    private Coroutine stunCoroutine;

    [SerializeField] private Flipper flipper;

    void Start()
    {
        radius = GetComponentInParent<CircleCollider2D>().radius;
        centerPosition = transform.position;
        SetRandomTargetX();
        timer = attackInterval;
        health = maxHealth;
        UpdateHealthNumber();
        currentDamage = touchDamage;
    }

    void Update()
    {
        if (!isWaiting)
        {
            Movement();
        }
    }

    private void Movement()
    {
        if (!isCharging)
        {
            chargeCooldownTimer += Time.deltaTime;
        }

        distance = Vector2.Distance(transform.position, player.transform.position);
        Vector2 direction = (player.transform.position - transform.position).normalized;

        //Charge state logic
        if (distance <= chargeRange && !isCharging && chargeCooldownTimer >= chargeCooldown)
        {
            StartCoroutine(StartChargeAfterDelay(1.0f));
        }

        // Charging behavior
        if (isCharging && !isStuned)
        {
            direction = (chargeTargetPosition - transform.position).normalized;
            rigid2D.velocity = new Vector2(direction.x * chargeSpeed, 0);
            chargeTimer += Time.deltaTime;

            if (chargeTimer >= chargeDuration || Mathf.Abs(transform.position.x - chargeTargetPosition.x) < 0.1f)
            {
                StopCharging();
                StartCoroutine(StartRetreatingAfterDelay(1.0f));
            }

            // Flip while charging
            if (direction.x > 0 && !m_FacingRight)
            {
                Flip();
                flipper.FlipText();
            }
            else if (direction.x < 0 && m_FacingRight)
            {
                Flip();
                flipper.FlipText();
            }
        }
        // Retreat behavior
        else if (isRetreating&&!isStuned)
        {
            direction = (transform.position - player.transform.position).normalized; // Retreat direction
            rigid2D.velocity = new Vector2(direction.x * idleSpeed, 0);

            // Flip while retreating
            if (transform.position.x < player.transform.position.x && !m_FacingRight)
            {
                Flip();
                flipper.FlipText();
            }
            else if (transform.position.x > player.transform.position.x && m_FacingRight)
            {
                Flip();
                flipper.FlipText();
            }

            if (distance >= chargeRange)
            {
                isRetreating = false; // Stop retreating if far enough from the player
            }
        }
        //// Logic for maintaining distance within the charge range (after retreat)
        //else if (distance <= chargeRange && distance > chaseRange)
        //{
        //    // Keep the player at chargeRange distance after retreat
        //    direction = (player.transform.position - transform.position).normalized;
        //    rigid2D.velocity = new Vector2(direction.x * idleSpeed, 0);

        //    // Flip to face the player while maintaining charge range
        //    if (direction.x > 0 && !m_FacingRight)
        //    {
        //        Flip();
        //    }
        //    else if (direction.x < 0 && m_FacingRight)
        //    {
        //        Flip();
        //    }

        //    if (distance <= chargeRange && chargeCooldownTimer >= chargeCooldown)
        //    {
        //        // Charge again when within range and cooldown is ready
        //        StartCoroutine(StartChargeAfterDelay(1.0f));
        //    }
        //}
        // Chase behavior
        else if (distance <= chaseRange && !isStuned)
        {
            rigid2D.velocity = new Vector2(direction.x * chaseSpeed, 0);
            sprite.sprite = chase;
            sprite.color = Color.red;

            // Flip while chasing
            if (direction.x > 0 && !m_FacingRight)
            {
                Flip();
                flipper.FlipText();
            }
            else if (direction.x < 0 && m_FacingRight)
            {
                Flip();
                flipper.FlipText();
            }
        }
        // Idle behavior
        else
        {
            // Only idle if the player is outside of the chase range
            if (distance > chaseRange && !isStuned)
            {
                float moveDirection = Mathf.Sign(targetX - transform.position.x);
                rigid2D.velocity = new Vector2(moveDirection * idleSpeed, rigid2D.velocity.y);
                sprite.sprite = idle;
                sprite.color = Color.green;

                // Flip while idling
                if (moveDirection > 0 && !m_FacingRight)
                {
                    Flip();
                    flipper.FlipText();
                }
                else if (moveDirection < 0 && m_FacingRight)
                {
                    Flip();
                    flipper.FlipText();
                }

                if (Mathf.Abs(transform.position.x - targetX) < 0.1f)
                {
                    SetRandomTargetX();
                }
            }
        }
    }

    private IEnumerator StartChargeAfterDelay(float delay)
    {
        isWaiting = true;
        rigid2D.velocity = Vector2.zero; // Stop movement
        yield return new WaitForSeconds(delay);
        chargeTargetPosition = player.transform.position; // Store the player's position at the time of charging
        isCharging = true;
        chargeTimer = 0;
        chargeCooldownTimer = 0;
        sprite.sprite = charge;
        sprite.color = Color.magenta;
        isWaiting = false;
        currentDamage = chargeDamage;
    }

    private void StopCharging()
    {
        isCharging = false;
        rigid2D.velocity = Vector2.zero;
        sprite.sprite = chase;
        sprite.color = Color.red;
        currentDamage = touchDamage;
    }

    private IEnumerator StartRetreatingAfterDelay(float delay)
    {
        isWaiting = true;
        rigid2D.velocity = Vector2.zero; // Stop movement
        yield return new WaitForSeconds(delay);
        isRetreating = true;
        isWaiting = false;
    }

    private void Flip()
    {
        m_FacingRight = !m_FacingRight;
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }

    private void SetRandomTargetX()
    {
        targetX = centerPosition.x + Random.Range(-idleRange, idleRange);
    }

    public void TakeDamage(int damage)
    {
        if (!isIframe)
        {
            health -= damage;
            UpdateHealthNumber();
            StopCharging();
            if (health <= 0)
            {
                Enemy.SetActive(false);
            }
        }
    }
    public void TakeKnockback(Vector2 knockback)
    {

        //rb2d.AddForce(knockback, ForceMode2D.Impulse);

        if (knockback != Vector2.zero)
        {
            rigid2D.velocity = knockback;
        }
        Debug.Log(knockback);

    }
    public void SetIframe(bool IframeBool)
    {
        isIframe = IframeBool;
    }
    public bool GetIframe()
    {
        return isIframe;
    }

    public void UpdateHealthNumber()
    {
        healthNumberEnemy.text = health.ToString();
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
        
        
        StopAllCoroutines();
        // Start a new stun coroutine with the new stun duration
        stunCoroutine = StartCoroutine(StunCoroutine(stunDuration));
    }

    // Coroutine to handle stun logic
    private IEnumerator StunCoroutine(float stunDuration)
    {
        SetCanChase(false); // Stop the enemy from chasing
        isCharging = false;
        isRetreating = false;
        isStuned = true;

        yield return new WaitForSeconds(stunDuration); // Wait for the stun duration

        SetCanChase(true); // Allow the enemy to chase again
        isStuned = false;
        isWaiting = false;
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Enviroment")) return;
    //    Debug.Log("Collision Enter");
    //    if (isCharging)
    //    {
    //        if (collision.gameObject.CompareTag("Player"))
    //        {
    //            StopCharging();
    //            StartCoroutine(StartRetreatingAfterDelay(1.0f));
    //        }
    //    }
    //}

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enviroment")) return;
        //Debug.Log("Trigger Stay, Collider: " + collision.name);

        timer += Time.deltaTime;

        if (timer >= attackInterval)
        {
            if (collision.gameObject.CompareTag("Player") && collision.gameObject.name == "Health")
            {
                timer = 0;
                playerHealth.TakeDamage(currentDamage);
            }
        }

        if (isCharging)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                StopCharging();
                StartCoroutine(StartRetreatingAfterDelay(1.0f));
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enviroment")) return;
        Debug.Log("Trigger Enter, Collider: " + other.name);
    }
}

