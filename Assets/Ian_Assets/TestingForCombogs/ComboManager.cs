using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComboManager : MonoBehaviour
{
    public ComboSequence currentCombo;
    public Animator animator;
    public GameObject target; // Set dynamically during gameplay

    private int currentActionIndex = 0;
    private float comboTimer = 0f;
    private bool isComboActive = false;
    private bool isActionInProgress = false;
    private float comboCooldownTimer = 0f; // Cooldown timer between combos
    public float comboCooldownDuration = 1f; // Time in seconds between combos

    void Update()
    {
        // Handle combo cooldown
        if (comboCooldownTimer > 0)
        {
            comboCooldownTimer -= Time.deltaTime;
        }

        // Handle combo timing and input for triggering the combo
        if (isComboActive)
        {
            comboTimer += Time.deltaTime;

            // End the combo if no input is received in the input window
            if (comboTimer > currentCombo.actions[currentActionIndex].inputWindow)
            {
                ResetCombo();
            }
        }

        // Handle input for triggering the combo
        if (Input.GetKeyDown(KeyCode.Joystick1Button2) && !isActionInProgress && comboCooldownTimer <= 0)
        {
            PerformComboAction();
        }
    }

    void PerformComboAction()
    {
        if (currentCombo == null || currentActionIndex >= currentCombo.actions.Length)
            return;

        // Get the current action in the combo
        ComboAction action = currentCombo.actions[currentActionIndex];

        // Start the action
        isActionInProgress = true;
        comboTimer = 0f;
        action.Execute(gameObject, target);

        // Play the animation
        if (animator != null && action.animation != null)
        {
            animator.Play(action.animation.name);
        }

        // Move to the next action after a delay
        StartCoroutine(NextActionWithDelay(action.duration));
    }

    IEnumerator NextActionWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Move to the next action if the combo is still active
        currentActionIndex++;

        // If the combo ends, reset and apply cooldown
        if (currentActionIndex >= currentCombo.actions.Length)
        {
            ResetCombo();
            comboCooldownTimer = comboCooldownDuration; // Set cooldown
        }
        else
        {
            isActionInProgress = false; // Allow the next input
            isComboActive = true;      // Keep the combo active
        }
    }

    void ResetCombo()
    {
        currentActionIndex = 0;
        comboTimer = 0f;
        isComboActive = false;
        isActionInProgress = false;
    }
}



