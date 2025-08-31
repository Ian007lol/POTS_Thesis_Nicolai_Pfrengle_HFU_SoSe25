using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class AttackEffectManager : MonoBehaviour
{
    [SerializeField] private GameObject attackEffectPrefab; // Prefab des Attack-Effects
    [SerializeField] private Transform raycastOrigin;       // Ursprungsort f�r den Raycast
    [SerializeField] private SpriteRenderer spriteRenderer; // SpriteRenderer des Objekts
    [SerializeField] private Transform parentTransform;

    private Sprite lastSprite; // Speichert das zuletzt verwendete Sprite
    private Coroutine effectCoroutine;
    private int counter = 0;


    public void StartAttackEffect(float spriteDuration, float fadeDuration)
    {
        if (effectCoroutine != null)
        {
            StopCoroutine(effectCoroutine);
        }
        effectCoroutine = StartCoroutine(TrackSpriteChanges(spriteDuration, fadeDuration));
    }

    private IEnumerator TrackSpriteChanges(float spriteDuration, float fadeDuration)
    {
        // �berwache den SpriteRenderer auf �nderungen
        while (spriteRenderer != null)
        {
            // Pr�fe, ob sich das Sprite ge�ndert hat
            if (spriteRenderer.sprite != lastSprite)
            {
                lastSprite = spriteRenderer.sprite;

                // Starte den Effekt f�r das neue Sprite
                SpawnAttackEffect(spriteRenderer.sprite, spriteDuration, fadeDuration);
            }

            yield return null; // Warten auf den n�chsten Frame
        }
    }

    public void SpawnAttackEffect(Sprite currentSprite, float spriteDuration, float fadeDuration)
    {

        // Position f�r den Raycast bestimmen
        Vector3 raycastPosition = raycastOrigin.position;
        raycastPosition.z -= 0.5f; // Beispielwert anpassen, falls notwendig

        Vector3 rayDirection = Vector3.forward; // Richtung des Raycasts

        // Raycast ausf�hren
        //Debug.DrawLine(raycastPosition, raycastPosition + rayDirection * 10f, Color.magenta, 1f);
        RaycastHit2D hit2D = Physics2D.Raycast(raycastPosition, rayDirection, 50f);

        if (hit2D.collider != null)
        {
            // Spawn das AttackEffect-GameObject

            bool isFacingRight = GameManager.Instance.characterController.isPlayerFacingRight();
            //Quaternion rotation = isFacingRight ? Quaternion.Euler(0, 0, -81) : Quaternion.Euler(-180, 0, 81);

            // Initialisiere das AttackEffect-Skript mit den entsprechenden Parametern

            counter++;
            if (counter % 2 == 0)
            {
                Color spriteColor = spriteRenderer.color;
                bool flipX = spriteRenderer.flipX;
                bool flipY = spriteRenderer.flipY;  
                GameObject attackEffect = Instantiate(attackEffectPrefab, hit2D.point, spriteRenderer.transform.rotation, parentTransform);
                attackEffect.transform.localScale = spriteRenderer.transform.localScale;
                attackEffect.transform.SetParent(null);
                AttackEffect attackEffectScript = attackEffect.GetComponent<AttackEffect>();
                attackEffectScript.Initialize(new Sprite[] { currentSprite }, spriteColor, spriteDuration, fadeDuration, flipX, flipY);
            }
        }
        else
        {
            //Debug.Log("Raycast2D hat nichts getroffen.");
        }

    }
}
