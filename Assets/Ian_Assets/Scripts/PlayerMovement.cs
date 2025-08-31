using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController2D controller;
    public Animator animator;
    bool jump = false;
    public float runSpeed = 40f;
    float horizontalMove = 0f;
    bool crouch = false;
    //private bool isGliding = false;
    bool isMovementAllowed = true;
    void Update()
    {
        if (DialogueManager.GetInstance() != null)
        {
            if (DialogueManager.GetInstance().dialogueIsPlaying)
                setMovementFalse();
            else
            {
                setMovementTrue();
            }
        }


        if (isMovementAllowed)
        {
            horizontalMove = Input.GetAxisRaw("Horizontal") * runSpeed;

            animator.SetFloat("speed", Mathf.Abs(horizontalMove));

            //if (Input.GetButtonDown("Jump")){

            //    jump = true;
            //    //animator.SetBool("isJumping", true);
            //    //print(jump);
            //}

            if (Input.GetButtonDown("Crouch"))
            {

                crouch = true;

            }
            else if (Input.GetButtonUp("Crouch"))
            {
                crouch = false;
            }

            //animator.SetBool("crouch", crouch);

            if (Input.GetButtonDown("Jump") && controller.m_Grounded)
            {
                jump = true;
            }

           /* if (Input.GetButton("Jump") && !controller.m_Grounded && !isGliding)
            {
                // Gleiten nur aktivieren, wenn die Sprungkraft vollst�ndig wirkt
                if (controller.m_Rigidbody2D.velocity.y <= 0) // Nach oben ist der Wert positiv
                {
                    controller.StartGliding();
                    isGliding = true;
                }
            }

            // Gleiten stoppen, wenn die Sprungtaste losgelassen wird
            if (!Input.GetButton("Jump") && isGliding)
            {
                controller.StopGliding();
                isGliding = false;
            }*/
        }
        else
        {
            animator.SetFloat("speed", 0);
        }
    }

    public void setMovementFalse()
    {
        isMovementAllowed = false;
    }
    public void setMovementTrue()
    {
        isMovementAllowed = true;
    }
    public bool getMovement()
    {
        return isMovementAllowed;
    }

    public void OnLanding()
    {
        animator.SetBool("isJumping", false);
    }

    public void OnCrouching(bool isCrouching)
    {
        animator.SetBool("crouch", isCrouching);
    }

    void FixedUpdate()
    {
        if (DialogueManager.GetInstance() != null)
        {
            if (DialogueManager.GetInstance().dialogueIsPlaying)
                setMovementFalse();
            else
            {
                setMovementTrue();
            }
        }

        float horizontalInput = Input.GetAxis("Horizontal"); // Links/Rechts
        float verticalInput = Input.GetAxis("Vertical");     // Hoch/Runter

        /*if (isGliding)
        {
            controller.Glide(horizontalInput, verticalInput); // Gleitbewegung
        }
        else
        {
            controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump);
        }*/

        //Move our character
        controller.Move(horizontalMove * Time.fixedDeltaTime, crouch, jump);
        jump = false;


    }
}
