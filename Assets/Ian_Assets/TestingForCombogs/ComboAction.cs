using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Combo Action")]
public class ComboAction : ScriptableObject
{
    [System.Serializable]
public class ColliderDefinition
{
    public Vector2 offset;
    public Vector2 size = new Vector2(1f, 1f);
    public float startTime; // Time in seconds when the collider becomes active
    public float endTime;   // Time in seconds when the collider is destroyed
    public Vector2 knockback = new Vector2(0f, 0f);
    public float pullStrength = 0;
    public float damage = 0;
    public float stunDuration =0;
}


    public string actionName;
    public AnimationClip animation;
    public AnimationClip animationTamashi;
    public float duration;   // Total time the action lasts
    public float inputWindow; // Time to input the next action
    public KeyCode keyCode; // Button to trigger the action
    [HideInInspector]
    public List<ColliderDefinition> colliders = new List<ColliderDefinition>();
    private ColliderDefinition currentCollider;


    // Execute the action, including creating colliders and applying knockback
    public void Execute(GameObject user, GameObject target)
{
    foreach (var collider in colliders)
    {
        // Start a coroutine for each collider's activation and deactivation
        user.GetComponent<ComboManagerV2>().StartCoroutine(HandleCollider(user, collider));
        
    }
}

private IEnumerator HandleCollider(GameObject user, ColliderDefinition collider)
{
    
    // Wait until the start time
    
    yield return new WaitForSeconds(collider.startTime);
    currentCollider = collider;
    //Debug.Log(currentCollider.knockback);
    // Create the collider
    var boxCollider2D = user.AddComponent<BoxCollider2D>();
    boxCollider2D.size = collider.size;
    boxCollider2D.offset = collider.offset;
    boxCollider2D.isTrigger = true;

    //Debug.Log($"Collider activated at {Time.time} with offset {collider.offset} and size {collider.size}");
    
    // Wait until the end time
    yield return new WaitForSeconds(collider.endTime - collider.startTime);

    // Destroy the collider
    if (boxCollider2D != null)
    {
        Destroy(boxCollider2D);
        //Debug.Log($"Collider deactivated at {Time.time}");
    }
    if (currentCollider == collider)
    {
        currentCollider = null;
        //Debug.Log("currentCollider reset to null.");
    }
}
    public Vector2 GetKnockback()
    {
        return currentCollider != null ? currentCollider.knockback : Vector2.zero;
    }
    public float GetDamage()
    {
        return currentCollider != null ? currentCollider.damage : 0;
    }
    public float GetStunDuration()
    {
        return currentCollider != null ? currentCollider.stunDuration : 0;
    }


}



