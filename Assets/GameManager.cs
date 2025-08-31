using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int MoraleCount;
    public AttackEffectManager attackEffectManager;
    public LoadSpritesFromFolder loadSpritesFromFolder;
    public CharacterController2D characterController;

    private void Awake()
    {
        Debug.Log("Awake");
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return; // Prevent further execution on the destroyed instance
        }
    }

    private void Start()
    {
        AssignReferences();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; // Unsubscribe when GameManager is destroyed
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"Scene loaded: {scene.name}");
        AssignReferences();
    }

    private void AssignReferences()
    {
        // Dynamically find the AttackEffectManager in the scene
        if (attackEffectManager == null)
        {
            attackEffectManager = FindObjectOfType<AttackEffectManager>();
            if (attackEffectManager == null)
            {
                Debug.LogError("AttackEffectManager not found in the scene.");
            }
            else
            {
                Debug.Log("AttackEffectManager assigned successfully.");
            }
        }

        // Find CharacterController2D in the scene
        if (characterController == null)
        {
            characterController = FindObjectOfType<CharacterController2D>();
            if (characterController == null)
            {
                Debug.LogError("CharacterController2D not found in the scene.");
            }
            else
            {
                Debug.Log("CharacterController2D assigned successfully.");
            }
        }

        // Find LoadSpritesFromFolder in the scene
        if (loadSpritesFromFolder == null)
        {
            loadSpritesFromFolder = FindObjectOfType<LoadSpritesFromFolder>();
            if (loadSpritesFromFolder == null)
            {
                Debug.LogError("LoadSpritesFromFolder not found in the scene.");
            }
            else
            {
                Debug.Log("LoadSpritesFromFolder assigned successfully.");
            }
        }
    }
}
