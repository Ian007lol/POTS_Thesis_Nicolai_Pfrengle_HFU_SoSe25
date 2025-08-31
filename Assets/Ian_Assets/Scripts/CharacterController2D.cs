using UnityEngine;
using UnityEngine.Events;

public class CharacterController2D : MonoBehaviour
{
    [SerializeField] private float m_JumpForce = 400f;                          // Amount of force added when the player jumps.
    //[Range(0, 1)][SerializeField] private float m_CrouchSpeed = .36f;           // Amount of maxSpeed applied to crouching movement. 1 = 100%
    [Range(0, .3f)][SerializeField] private float m_MovementSmoothing = .05f;   // How much to smooth out the movement
    [SerializeField] private bool m_AirControl = false;                         // Whether or not a player can steer while jumping;
    [SerializeField] private LayerMask m_WhatIsGround;                          // A mask determining what is ground to the character
    [SerializeField] private Transform m_GroundCheck;                           // A position marking where to check if the player is grounded.
    //[SerializeField] private Transform m_CeilingCheck;                          // A position marking where to check for ceilings
    //[SerializeField] private Collider2D m_CrouchDisableCollider;                // A collider that will be disabled when crouching

    [SerializeField] private float glideGravityScale = 0.75f; // Reduzierte Schwerkraft
    [SerializeField] private float glideHorizontalSpeed = 4f; // Horizontale Gleitgeschwindigkeit
    [SerializeField] private float glideVerticalForce = 2f;   // Vertikale Gleitkraft
    [SerializeField] private float minSpeed = 1.5f;

    const float k_GroundedRadius = .2f; // Radius of the overlap circle to determine if grounded
    public bool m_Grounded;            // Whether or not the player is grounded.
    const float k_CeilingRadius = .2f; // Radius of the overlap circle to determine if the player can stand up
    public Rigidbody2D m_Rigidbody2D;
    private bool m_FacingRight = true;  // For determining which way the player is currently facing.
    private Vector3 m_Velocity = Vector3.zero;
    private bool isGliding = false;
    private float currentSpeed;


    [Header("Events")]
    [Space]

    public UnityEvent OnLandEvent;

    [System.Serializable]
    public class BoolEvent : UnityEvent<bool> { }

    public BoolEvent OnCrouchEvent;
    //private bool m_wasCrouching = false;
    public PlayerMovement pm;
    private void Awake()
    {
        m_Rigidbody2D = GetComponent<Rigidbody2D>();

        if (OnLandEvent == null)
            OnLandEvent = new UnityEvent();

        if (OnCrouchEvent == null)
            OnCrouchEvent = new BoolEvent();


    }

    private void FixedUpdate()
    {
        bool wasGrounded = m_Grounded;
        m_Grounded = false;

        // The player is grounded if a circlecast to the groundcheck position hits anything designated as ground
        // This can be done using layers instead but Sample Assets will not overwrite your project settings.
        Collider2D[] colliders = Physics2D.OverlapCircleAll(m_GroundCheck.position, k_GroundedRadius, m_WhatIsGround);
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].gameObject != gameObject)
            {
            	m_Grounded = true;
            	if (!wasGrounded)
            		OnLandEvent.Invoke();
            }
            /*if (colliders[i].CompareTag("Ground"))
            {
                // Der Collider hat das Tag "Ground"
                m_Grounded = true;
                if (!wasGrounded)
                    OnLandEvent.Invoke();
            }*/
        }
        /*if (isGliding && Mathf.Abs(m_Rigidbody2D.velocity.y) <= 0.01f)
        {
            StartFalling();
        }*/
    }


    public void Move(float move, bool crouch, bool jump)
    {
        if (pm.getMovement())
        {
            // If crouching, check to see if the character can stand up
            if (!crouch)
            {
                // If the character has a ceiling preventing them from standing up, keep them crouching
                /*if (Physics2D.OverlapCircle(m_CeilingCheck.position, k_CeilingRadius, m_WhatIsGround))
                {
                    crouch = true;
                    //Debug.Log("Crouching");
                }*/
            }

            //only control the player if grounded or airControl is turned on
            if (m_Grounded || m_AirControl)
            {

                // If crouching
                //if (crouch)
                //{

                //	if (!m_wasCrouching)
                //	{
                //		m_wasCrouching = true;
                //		OnCrouchEvent.Invoke(true);
                //	}

                //	// Reduce the speed by the crouchSpeed multiplier
                //	move *= m_CrouchSpeed;

                //	// Disable one of the colliders when crouching
                //	if (m_CrouchDisableCollider != null)
                //		m_CrouchDisableCollider.enabled = false;
                //} else
                //{
                //	// Enable the collider when not crouching
                //	if (m_CrouchDisableCollider != null)
                //		m_CrouchDisableCollider.enabled = true;

                //	if (m_wasCrouching)
                //	{
                //		m_wasCrouching = false;
                //		OnCrouchEvent.Invoke(false);
                //	}
                //}

                // Move the character by finding the target velocity
                Vector3 targetVelocity = new Vector2(move * 10f, m_Rigidbody2D.velocity.y);
                // And then smoothing it out and applying it to the character
                m_Rigidbody2D.velocity = Vector3.SmoothDamp(m_Rigidbody2D.velocity, targetVelocity, ref m_Velocity, m_MovementSmoothing);

                // If the input is moving the player right and the player is facing left...
                if (move > 0 && !m_FacingRight)
                {
                    // ... flip the player.
                    Flip();
                }
                // Otherwise if the input is moving the player left and the player is facing right...
                else if (move < 0 && m_FacingRight)
                {
                    // ... flip the player.
                    Flip();
                }
            }
            // If the player should jump...
            if (m_Grounded && jump)
            {
                // Add a vertical force to the player.
                m_Grounded = false;
                m_Rigidbody2D.AddForce(new Vector2(0f, m_JumpForce));
            }
        }
        else
        {

            Vector3 targetVelocity = new Vector2(0 * 10f, m_Rigidbody2D.velocity.y);
            m_Rigidbody2D.velocity = Vector3.SmoothDamp(m_Rigidbody2D.velocity, targetVelocity, ref m_Velocity, m_MovementSmoothing);


        }
    }


    private void Flip()
    {
        // Switch the way the player is labelled as facing.
        m_FacingRight = !m_FacingRight;

        // Multiply the player's x local scale by -1.
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }

    public bool isPlayerFacingRight()
    {

        return m_FacingRight;

    }

    public void Glide(float horizontalInput, float verticalInput)
    {
        if (!isGliding) return;

        m_Rigidbody2D.gravityScale = glideGravityScale;

        float directionMultiplier = isPlayerFacingRight() ? 1f : -1f;
        float horizontalSpeed = Mathf.Abs(m_Rigidbody2D.velocity.x);
        float angle = Mathf.Atan2(verticalInput, horizontalInput * directionMultiplier) * Mathf.Rad2Deg;

        if (currentSpeed == 0)
        {
            currentSpeed = glideHorizontalSpeed; // Initialisiere die aktuelle Geschwindigkeit beim Starten des Gleitens }
        }

        if (horizontalSpeed < minSpeed)
        {
            angle = Mathf.Clamp(angle, -90f, 90f);
        }
        else
        {
            angle = Mathf.Clamp(angle, -120f, 60f);
        }

        // Calculate speed adjustment based on angle
        float speedAdjustment = Mathf.Clamp01(1f - Mathf.Abs(angle) / 90f);
        float speed = glideHorizontalSpeed * speedAdjustment;

        // Reduce vertical movement if angle is greater than 0�
        if (angle > 0f)
        {
            currentSpeed -= Time.fixedDeltaTime * 1f; // Kontinuierliches Abbremsen
            Debug.Log("Speed: " + currentSpeed);
            if (currentSpeed <= minSpeed) // Wenn die Mindestgeschwindigkeit erreicht wurde
            {
                Debug.Log("Speed " + currentSpeed + " is smaller that minSpeed!!!!!");
                angle = 0f; // Spieler kann nicht weiter nach oben gleiten
            }

            m_Rigidbody2D.velocity = new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad) * currentSpeed * directionMultiplier,
                Mathf.Max(Mathf.Sin(angle * Mathf.Deg2Rad) * currentSpeed, -minSpeed)
            );
        }
        else
        {
            Vector2 glideVelocity = new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad) * currentSpeed * directionMultiplier,
                Mathf.Sin(angle * Mathf.Deg2Rad) * currentSpeed
            );

            if (Mathf.Abs(m_Rigidbody2D.velocity.y) <= 0.01f)
            {
                glideVelocity.y = -Mathf.Abs(glideVerticalForce);
            }

            m_Rigidbody2D.velocity = glideVelocity;
        }
    }

    private void StartFalling()
    {
        m_Rigidbody2D.velocity = new Vector2(
            glideHorizontalSpeed * (isPlayerFacingRight() ? 1f : -1f),
            -Mathf.Abs(glideVerticalForce)
        );
    }



    public void StartGliding()
    {
        if (m_Grounded) return; // Only glide in the air

        isGliding = true;
        currentSpeed = glideHorizontalSpeed;
        m_Rigidbody2D.gravityScale = glideGravityScale; // Reduce gravity
    }

    public void StopGliding()
    {
        isGliding = false;
        currentSpeed = 0;
        m_Rigidbody2D.gravityScale = 1f; // Restore normal gravity
    }
}

