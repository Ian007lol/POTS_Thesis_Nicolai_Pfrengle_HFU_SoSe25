using UnityEngine;
using System.Collections;
using System.Diagnostics.Tracing;
using Unity.VisualScripting;

public class AttackEffect : MonoBehaviour
{
    private Sprite[] attackSprites;
    private float spriteDuration;
    private float fadeDuration;
    private Color spriteColor;
    bool flipX;
    bool flipY;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float alphaValue = 0.6f;

    public void Initialize(Sprite[] sprites, Color color, float duration, float fade, bool flipx, bool flipy)
    {
        attackSprites = sprites;
        spriteDuration = duration;
        fadeDuration = fade;
        spriteColor = color;
        flipX = flipx;
        flipY = flipy;

        StartCoroutine(AttackEffectCorou());
        StartCoroutine(DestroyGameObject());

    }

    private IEnumerator AttackEffectCorou()
    {
        for (int i = 0; i < attackSprites.Length; i++)
        {
            spriteRenderer.sprite = attackSprites[i];
            spriteRenderer.color = spriteColor;
            spriteRenderer.flipX = flipX;
            spriteRenderer.flipY = flipY;
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, alphaValue);
            yield return new WaitForSeconds(spriteDuration);
        }

        StartCoroutine(FadeOutSprites(attackSprites));

    }

    private IEnumerator FadeOutSprites(Sprite[] attackSprite)
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(alphaValue, 0f, elapsedTime / fadeDuration);
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, alpha);
            yield return null;
        }
        //Debug.Log("GameObject about to be destroyed!");
        //Destroy(gameObject);
    }
    private IEnumerator DestroyGameObject()
    {
        yield return new WaitForSeconds(spriteDuration + fadeDuration +1);
        //Debug.Log("GameObject about to be destroyed!");
        Destroy(this.gameObject);
    }
}
