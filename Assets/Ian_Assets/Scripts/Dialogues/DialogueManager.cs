
using TMPro;
using UnityEngine;
using Ink.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using Unity.VisualScripting;
using UnityEngine.SearchService;

public class DialogueManager : MonoBehaviour
{
    [Header("Params")]
    [SerializeField] private float typingSpeed = 0.04f;
    
    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private GameObject continueIcon;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI displayNameText;
    [SerializeField] private Animator portraitAnimator;
    private Animator layoutAnimator;
    [Header("Choices UI")]
    [SerializeField] private GameObject[] choices;
    private TextMeshProUGUI[] choicesText;
    private Story currentStory;
    public bool dialogueIsPlaying {get; private set;}
    private bool canContinueToNextLine = false;
    private bool isWaitingForChoice = false;
    public QuestManager questManager;
    private static DialogueManager instance;
    private Coroutine displayLineCoroutine;

    private const string SPEAKER_TAG = "speaker";
    private const string PORTRAIT_TAG = "portrait";
    private const string LAYOUT_TAG = "layout";




    private void Awake()
    {
        if(instance != null)
        {
         Debug.LogWarning("Found more than one Dialogue Manager in the scene (Only 1 allowed)");
        }

        instance = this;
        
    }

    public static DialogueManager GetInstance()
    {
        return instance;
    }

    private void Start()
    {

        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);

        //get the layout animator
        layoutAnimator = dialoguePanel.GetComponent<Animator>();

        //get all of the choices text
        choicesText = new TextMeshProUGUI[choices.Length];
        int index = 0;
        
        foreach(GameObject choice in choices)
        {
            choicesText[index] = choice.GetComponentInChildren<TextMeshProUGUI>();
            index++;
        }
        

    }

   private void Update()
{
    if (!dialogueIsPlaying)
    {
        return;
    }
    
    // Prevent continuing the story if waiting for a choice
    if (canContinueToNextLine
        &&!isWaitingForChoice
        &&currentStory.currentChoices.Count == 0 && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0)))
    {
        ContinueStory();
    }
}


    public void EnterDialogueMode(TextAsset inkJSON)
    {
        currentStory = new Story(inkJSON.text);
        dialogueIsPlaying = true;
        dialoguePanel.SetActive(true);

        


        ContinueStory();
        isWaitingForChoice = false;

    }
    private IEnumerator ExitDialogueMode()
{
    yield return new WaitForSeconds(0.2f);

    
    dialogueIsPlaying = false;
    dialoguePanel.SetActive(false);
    dialogueText.text = "";

    // Reset the flag
    isWaitingForChoice = false;
}

    private IEnumerator WasSolldes()
{
    yield return new WaitForSeconds(0.1f);

    // Diggi, wenn das funktioniert...
    isWaitingForChoice = false;
}


   private void ContinueStory()
{
    if (currentStory.canContinue)
    {
        if(displayLineCoroutine != null)
        {
         StopCoroutine(displayLineCoroutine);
        }
        // Set text for the current dialogue line
        displayLineCoroutine = StartCoroutine(DisplayLine(currentStory.Continue()));
        //handle tags
        HandleTags(currentStory.currentTags);
       
    }
    else
    {
        // If the story cannot continue, exit dialogue mode
        StartCoroutine(ExitDialogueMode());
    }
    
StartCoroutine(WasSolldes());

}

private void HandleTags(List<string> currentTags)
{

//loop through each tag and handle it accordingly
foreach(string tag in currentTags)
{
//parse the tag
    string[] splitTag = tag.Split(':');
    if (splitTag.Length !=2)
    {
        Debug.LogError("Tag could not be appropiately parsed: " + tag);
    }
    string tagKey = splitTag[0].Trim();
    string tagValue = splitTag[1].Trim();

    switch (tagKey)
    {
        case SPEAKER_TAG:
            displayNameText.text = tagValue;
            break;
        case PORTRAIT_TAG:
            portraitAnimator.Play(tagValue);
            break;
        case LAYOUT_TAG:
            layoutAnimator.Play(tagValue);
            break;
        default:
            Debug.LogWarning("Tag came in but is not currently being handled: " + tag);
            break;
    
    }

}

}

    private void DisplayChoices()
{
    List<Choice> currentChoices = currentStory.currentChoices;

    // Defensive check to make sure our UI can support the number of choices coming in
    if (currentChoices.Count > choices.Length)
    {
        Debug.LogError("More choices were given than the UI can support. Number of choices given: " + currentChoices.Count);
    }

    int index = 0;
    // Enable and initialize the choices up to the amount of choices for this line of dialogue
    foreach (Choice choice in currentChoices)
    {
        choices[index].gameObject.SetActive(true);
choicesText[index].text = choice.text;

// Get the preferred width of the text and dynamically adjust the size of the button
float textWidth = choicesText[index].preferredWidth;
choices[index].GetComponent<RectTransform>().sizeDelta = new Vector2(textWidth + 20, choices[index].GetComponent<RectTransform>().sizeDelta.y); // Add padding (e.g., 20) to the width

index++;
        
    }

    // Go through the remaining choices the UI supports and make sure they're hidden
    for (int i = index; i < choices.Length; i++)
    {
        choices[i].gameObject.SetActive(false);
        // Set the flag to indicate that we are waiting for a choice
        isWaitingForChoice = true;
    }

    

    StartCoroutine(SelectFirstChoice());
}


    private IEnumerator SelectFirstChoice()
    {
        // Event System requires we clear it frist, then wait
        // for at least one frame before we set the current selected object.
        EventSystem.current.SetSelectedGameObject(null);
        yield return new WaitForEndOfFrame();
        EventSystem.current.SetSelectedGameObject(choices[0].gameObject);
    
    }

    public void MakeChoice(int choiceIndex)
{

    if(canContinueToNextLine)
    {
    currentStory.ChooseChoiceIndex(choiceIndex);
    StartCoroutine(WasSolldes());
    // Continue the story
    ContinueStory();
    // Reset the flag since the choice was made
    }
    
}
    private void HideChoices()
    {
    
        foreach (GameObject choiceButton in choices)
        {
            choiceButton.SetActive(false);
        }
    
    }
    private IEnumerator DisplayLine(string line)
    {
        //set the text to the full line, but set the visible characters to 0
        dialogueText.text = line;
        dialogueText.maxVisibleCharacters = 0;
        continueIcon.SetActive(false);
        canContinueToNextLine = false;

        bool isAddingRichTextTag=false;
        HideChoices();
        int counter = 0;
        foreach (char letter in line.ToCharArray())
        {
        
            if((Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.JoystickButton0))  && counter > 3)
            {
                dialogueText.maxVisibleCharacters = line.Length;
                break;
            }

            if(letter == '<' || isAddingRichTextTag)
            {
                isAddingRichTextTag = true;
                counter++;
                if(letter == '>')
                {
                    isAddingRichTextTag = false;
                }
            }
            else
            {
            dialogueText.maxVisibleCharacters++;
            yield return new WaitForSeconds(typingSpeed);
            counter++;
            }

            
        }
        continueIcon.SetActive(true);
         // Display choices, if any, for this dialogue line
        DisplayChoices();
        canContinueToNextLine = true;
        StartCoroutine(WasSolldes());
    }

}
