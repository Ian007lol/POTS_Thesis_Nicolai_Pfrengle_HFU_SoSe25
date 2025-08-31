using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class WorldColorChangeScript : MonoBehaviour
{
    public Material worldMaterial; // Material, das den Shader verwendet
    public Transform player;
    public Transform triggerPoint; // Punkt, ab dem die Farb�nderung beginnt
    public float changeDistance = 10.0f; // Entfernung, bei der die Farb�nderung startet

    void Update()
    {
        // Berechne die Entfernung des Spielers zum Triggerpunkt
        float distance = Vector3.Distance(player.position, triggerPoint.position);

        // Wenn der Spieler in die Reichweite kommt, �ndere den Lerp-Wert
        if (distance <= changeDistance)
        {
            // Berechne einen Wert zwischen 0 und 1 basierend auf der Entfernung
            float lerpValue = 1.0f - (distance / changeDistance);
            worldMaterial.SetFloat("_LerpFactor", lerpValue); // '_LerpFactor' ist der Float in deinem Shader
        }
    }
}
