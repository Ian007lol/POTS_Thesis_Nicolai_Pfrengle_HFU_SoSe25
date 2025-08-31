using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEditor;


[CustomEditor(typeof(ComboAction))]
public class ComboActionEditor : Editor
{
    public override void OnInspectorGUI()
    {
        ComboAction comboAction = (ComboAction)target;

        // Draw default inspector for other fields
        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Colliders", EditorStyles.boldLabel);

        // Add button to add a new collider
        if (GUILayout.Button("Add Collider"))
        {
            comboAction.colliders.Add(new ComboAction.ColliderDefinition());
        }

        // Display all colliders
        for (int i = 0; i < comboAction.colliders.Count; i++)
        {
            var collider = comboAction.colliders[i];

            EditorGUILayout.Space();
            EditorGUILayout.LabelField($"Collider {i + 1}", EditorStyles.boldLabel);
            collider.damage = EditorGUILayout.FloatField("Damage", collider.damage);
            collider.stunDuration = EditorGUILayout.FloatField("Stun Duration", collider.stunDuration);
            collider.startTime = EditorGUILayout.FloatField("Start Time", collider.startTime);
            collider.endTime = EditorGUILayout.FloatField("End Time", collider.endTime);
            collider.offset = EditorGUILayout.Vector2Field("Offset", collider.offset);
            collider.size = EditorGUILayout.Vector2Field("Size", collider.size);
            collider.knockback = EditorGUILayout.Vector2Field("Knockback", collider.knockback);
            

            // Add button to remove the collider
            if (GUILayout.Button($"Remove Collider {i + 1}"))
            {
                comboAction.colliders.RemoveAt(i);
                break; // Prevent iteration issues
            }
        }

        // Apply changes to the ScriptableObject
        if (GUI.changed)
        {
            EditorUtility.SetDirty(comboAction);
        }
    }}
