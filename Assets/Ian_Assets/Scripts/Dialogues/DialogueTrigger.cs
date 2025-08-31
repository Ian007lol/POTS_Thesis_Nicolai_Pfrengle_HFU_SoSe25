using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Visual Cue")]
    [SerializeField] private GameObject visualCue;

    [Header("Ink JSON")]
    [SerializeField] private TextAsset inkJSON;

    [Header("References")]
    [SerializeField] private ComboManagerV2 comboManager;

    private bool playerInRange;
    private void Awake()
    {
        playerInRange = false;
        visualCue.SetActive(false);

    }

    private void Update()
    {
        if(playerInRange && !DialogueManager.GetInstance().dialogueIsPlaying)
        {
            visualCue.SetActive(true);
            

            if(Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.JoystickButton2))
            {
                DialogueManager.GetInstance().EnterDialogueMode(inkJSON);
            }

        }
        else
        {
            
            visualCue.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.tag == "Player" && collider.gameObject.name == "NPC_Interact")
        {
            comboManager.SetCanAttack(false);
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
    
        if(collider.gameObject.tag == "Player" && collider.gameObject.name == "NPC_Interact")
        {
            playerInRange = false;
            comboManager.SetCanAttack(true);
        }

    }
}
