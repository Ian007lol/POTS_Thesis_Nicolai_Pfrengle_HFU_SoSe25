using UnityEngine;

public class LoadSpritesFromFolder : MonoBehaviour
{
    [SerializeField] private string folderPath = "Assets/Resources/AttackAnims/Wheel";// Pfad zum Ordner innerhalb von Resources

    public Sprite[] attackSprites;

    void Start()
    {
        LoadSprites();
    }

    private void LoadSprites()
    {
        // Laden aller Sprites aus dem angegebenen Ordner innerhalb von Resources
        attackSprites = Resources.LoadAll<Sprite>(folderPath);

        if (attackSprites.Length > 0)
        {
            Debug.Log("Sprites erfolgreich geladen: " + attackSprites.Length);
        }
        else
        {
            Debug.LogWarning("Keine Sprites im Ordner gefunden: " + folderPath);
        }
    }

    public Sprite[] GetAttackSprites()
    {
        return attackSprites;
    }
}

