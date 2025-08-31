using UnityEngine;

public class AufbauShader : MonoBehaviour
{ 
    public Material material; // Referenz auf das Material, das den Shader verwendet
    
    public string floatProperty1 = "_ausbreitung"; // Name der ersten Shader-Property
    public string floatProperty2 = "_strength"; // Name der zweiten Shader-Property
    public string floatProperty3 = "_Fade"; // Name der dritten Shader-Property

    //private float value1 = 4f;
    //private float value2 = 0f;
    //private float value3 = 0.3f;

    //public float speed1 = 0.8f;
    //public float speed2 = 0.1f;
    //public float speed3 = 0.01f;

    public float duration = 10f; // Total duration of the effect
    private float elapsedTime = 0f;

    public AnimationCurve progressionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f); // Allows you to define easing

    private Material treeMaterial;

    void Start()
    {
        // Erstellen einer neuen Materialinstanz für jedes Baumobjekt (z. B. das Objekt, auf das dieses Skript angewendet wird)
        treeMaterial = new Material(material);
        // Weisen Sie das Material dem Renderer des Baums zu
        GetComponent<Renderer>().material = treeMaterial;
    }

    //void Update()
    //{
    //    // Werte aktualisieren
    //    value1 -= speed1 * Time.deltaTime;
    //    value2 += speed2 * Time.deltaTime;
    //    value3 -= speed3 * Time.deltaTime;

    //    // Werte innerhalb der Grenzen halten
    //    value1 = Mathf.Clamp(value1, 0f, 4f);
    //    value2 = Mathf.Clamp(value2, 0f, 1f);
    //    value3 = Mathf.Clamp(value3, 0f, 1f);

    //    // Werte an den Shader übergeben
    //    treeMaterial.SetFloat(floatProperty1, value1);
    //    treeMaterial.SetFloat(floatProperty2, value2);
    //    treeMaterial.SetFloat(floatProperty3, value3);
    //    // Debug.Log("Value1: " + value1 + " Value2: " + value2 + " Value3: " + value3);
    //}

    void Update()
    {
        // Advance time
        elapsedTime += Time.deltaTime;
        float normalizedTime = Mathf.Clamp01(elapsedTime / duration);

        // Use the curve to calculate eased time
        float easedTime = progressionCurve.Evaluate(normalizedTime);

        // Map eased time to property values
        float value1 = Mathf.Lerp(4f, 0f, easedTime); // Start from 4, go to 0
        float value2 = Mathf.Lerp(0f, 1f, easedTime); // Start from 0, go to 1
        float value3 = Mathf.Lerp(0.3f, 0f, easedTime); // Start from 0.3, go to 0

        // Apply to shader
        treeMaterial.SetFloat(floatProperty1, value1);
        treeMaterial.SetFloat(floatProperty2, value2);
        treeMaterial.SetFloat(floatProperty3, value3);

        // Debug.Log("Eased Time: " + easedTime + " Value1: " + value1 + " Value2: " + value2 + " Value3: " + value3);
    }

}
