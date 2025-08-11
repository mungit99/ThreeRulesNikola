using System;
using System.Collections;
using UnityEngine;

public class FinalBossFlashAnimation : MonoBehaviour
{
    [SerializeField] FinalBoss finalBoss;

    private SpriteRenderer spriteRenderer;
    private Color flashWhenHitColor = Color.blue;
    private float flashDuration = 0.1f;
    private Color originalColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    private void Start()
    {
        finalBoss.OnDamageTaken += FinalBoss_OnDamageTaken;
    }

    private void FinalBoss_OnDamageTaken(object sender, EventArgs e)
    {
        StartCoroutine(FlashAnimation());
    }

    private IEnumerator FlashAnimation()
    {
        // Animates the Final Boss getting hurt with a flashing blue effect
        spriteRenderer.color = flashWhenHitColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = flashWhenHitColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }
}
