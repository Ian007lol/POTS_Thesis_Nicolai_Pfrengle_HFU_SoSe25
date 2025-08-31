using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ComboManagerV2 : MonoBehaviour
{
    private ComboSequence currentCombo;
    public Animator animator;
    public Animator animatorTamashi;

    public GameObject target; // Set dynamically during gameplay

    private int currentActionIndex = 0;
    private float comboTimer = 0f;
    private bool isComboActive = false;
    private bool isActionInProgress = false;
    private float comboCooldownTimer = 0f; // Cooldown timer between combos
    public float comboCooldownDuration = 2f; // Time in seconds between combos
    public ComboSequence[] comboList;
    private List<ComboSequence> tempComboList = new List<ComboSequence>();
    public CharacterController2D characterController;
    public Sprite[] attackSprites;
    public float attackEffectSpriteDuration;
    public float attackEffectFadeDuration;
    private bool canAttack = true;


    void Update()
    {
        if (DialogueManager.GetInstance() != null && (DialogueManager.GetInstance().dialogueIsPlaying || !canAttack))
        {
            
                return;
           
        }
        // Handle combo cooldown
        if (comboCooldownTimer > 0)
        {
            comboCooldownTimer -= Time.deltaTime;
        }

        // Handle combo timing
        if (isComboActive)
        {
            comboTimer += Time.deltaTime;

            if (comboTimer > currentCombo.actions[currentActionIndex].inputWindow)
            {
                //Debug.Log("Combo timed out.");
                ResetCombo();
            }
        }

        // Handle input for triggering the combo
        //Input for controller face button left
        if ((Input.GetKeyDown(KeyCode.JoystickButton2) || Input.GetKeyDown(KeyCode.Alpha1))&& !isActionInProgress && comboCooldownTimer <= 0 )
            PerformComboAction(KeyCode.JoystickButton2);

        //Input for controller face button up
        if ((Input.GetKeyDown(KeyCode.JoystickButton3)|| Input.GetKeyDown(KeyCode.Alpha2)) && !isActionInProgress && comboCooldownTimer <= 0)
            PerformComboAction(KeyCode.JoystickButton3);

        //Input for controller face button right
        if ((Input.GetKeyDown(KeyCode.JoystickButton1)|| Input.GetKeyDown(KeyCode.Alpha3)) && !isActionInProgress && comboCooldownTimer <= 0)
            PerformComboAction(KeyCode.JoystickButton1);
    }

    void PerformComboAction(KeyCode key)
    {

    
        /* Debug.Log($"PerformComboAction called with key: {key}");
    Debug.Log($"Current Action Index: {currentActionIndex}");
    Debug.Log($"Combo List Count: {comboList.Length}");*/

    // Log all combos in the comboList
    foreach (var combo in comboList)
    {
        //Debug.Log($"Combo Name: {combo?.name}, Actions Count: {combo?.actions?.Length}");
    }

        // If starting a new combo
        if (currentActionIndex == 0)
        {
            // Reset the temporary list for a new sequence
            tempComboList.Clear();

            foreach (var combo in comboList)
            {
                if (combo?.actions == null || combo.actions.Length == 0)
                {
                    //Debug.LogWarning("A combo in comboList is null or has no actions.");
                    continue;
                }

                // Check if the first action matches the pressed key
                if (combo.actions[0]?.keyCode == key)
                {
                    tempComboList.Add(combo);
                    //Debug.Log($"Combo added: {combo.name}. Key pressed: {key}");
                }
            }

            // Ensure there is at least one valid combo
            if (tempComboList.Count == 0)
            {
                //Debug.LogWarning("No valid combos match the input. Resetting combo.");
                ResetCombo();
                return;
            }

            // Start the first combo
            currentCombo = tempComboList[0];
        }
        else
        {
            // Filter the tempComboList based on the next key
            var validCombos = new List<ComboSequence>();

            foreach (var combo in tempComboList)
            {
                if (combo?.actions == null || currentActionIndex >= combo.actions.Length || combo.actions[currentActionIndex] == null)
                {
                    //Debug.LogWarning($"Combo {combo?.name} has no action at index {currentActionIndex} or is invalid.");
                    continue;
                }

                // Check if the current action matches the pressed key
                if (combo.actions[currentActionIndex]?.keyCode == key)
                {
                    validCombos.Add(combo);
                    //Debug.Log($"Combo continues: {combo.name}. Key pressed: {key}");
                }
            }

            // Update the tempComboList to keep only valid combos
            tempComboList = validCombos;

            // Ensure there is at least one valid combo
            if (tempComboList.Count == 0)
            {
                //Debug.LogWarning("No valid combos match the input. Resetting combo.");
                ResetCombo();
                return;
            }

            // Update currentCombo to the first valid combo
            currentCombo = tempComboList[0];
        }

        // Ensure currentCombo is not null
        if (currentCombo == null || currentCombo.actions == null || currentCombo.actions.Length == 0)
        {
            Debug.LogError("No valid combo found or currentCombo.actions is null/empty.");
            ResetCombo();
            return;
        }

        // Execute the current action
        ComboAction action = currentCombo.actions[currentActionIndex];
        if (action == null)
        {
            Debug.LogError($"Action at index {currentActionIndex} is null.");
            ResetCombo();
            return;
        }

        if (target == null)
        {
            Debug.LogError("Target is not set. Cannot execute action.");
            return;
        }

        isActionInProgress = true;
        comboTimer = 0f;
        action.Execute(this.gameObject, target);

        if (animator != null && action.animation != null && animatorTamashi != null && action.animationTamashi != null)
        {
            animator.Play(action.animation.name);
            animatorTamashi.Play(action.animationTamashi.name);
            Debug.Log("We are in here");
            GameManager.Instance.attackEffectManager.StartAttackEffect(attackEffectSpriteDuration, attackEffectFadeDuration);
        }

        StartCoroutine(NextActionWithDelay(action.duration));
    }



    IEnumerator NextActionWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        currentActionIndex++;
        if (currentActionIndex >= currentCombo.actions.Length)
        {
            ResetCombo();
            comboCooldownTimer = comboCooldownDuration;
        }
        else
        {
            isActionInProgress = false;
            isComboActive = true;
        }
    }

    void ResetCombo()
    {
        //Debug.Log("Combo reset.");
        currentActionIndex = 0;
        comboTimer = 0f;
        isComboActive = false;
        isActionInProgress = false;
    }
    IEnumerator StunEnemyFor(float delay,AI_Chase ai_chase)
    {
        ai_chase.SetCanChase(false);

        yield return new WaitForSeconds(delay);

        ai_chase.SetCanChase(true);
    }

    private void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Enemy") && other.name != "Damage" && currentCombo != null)
    {
        EnemyManager eH = other.GetComponent<EnemyManager>();
        AI_Chase aiChase = other.GetComponent<AI_Chase>();

        if (eH != null) 
        {
            // Apply damage
            eH.TakeDamage((int)currentCombo.actions[currentActionIndex].GetDamage()/2);

            // Apply stun (this will stop any current stun and reset with the new duration)
            eH.ApplyStun(currentCombo.actions[currentActionIndex].GetStunDuration());
          
            // Apply knockback
            if (characterController.isPlayerFacingRight())
                eH.TakeKnockback(currentCombo.actions[currentActionIndex].GetKnockback());
            else
                eH.TakeKnockback(new Vector2(currentCombo.actions[currentActionIndex].GetKnockback().x * -1, currentCombo.actions[currentActionIndex].GetKnockback().y));

            //Debug.Log(currentCombo.actions[currentActionIndex].GetDamage());
            //Debug.Log("Knockback: " + currentCombo.actions[currentActionIndex].GetKnockback());
        }
    }
}

public void SetCanAttack(bool state){

canAttack = state;

}


}
