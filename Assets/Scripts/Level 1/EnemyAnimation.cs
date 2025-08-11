using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    private SpriteRenderer spriteRenderer; 
    [SerializeField] private Sprite[] chaseSpriteArray;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Enemy enemy;   

    private float frameRate = 0.1f;
    private int currentFrame = 0;
    private float timer = 0f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = idleSprite;
    }

    private void Update()
    {
        if (enemy.IsChasing())
        {
            timer += Time.deltaTime;
            if (timer >= frameRate)
            {
                // Set the next sprite
                timer = 0f;
                currentFrame = (currentFrame + 1) % chaseSpriteArray.Length;
                spriteRenderer.sprite = chaseSpriteArray[currentFrame];
            }
        }
        else
        {
            // Enemy is standing
            spriteRenderer.sprite = idleSprite;
            timer = 0f;
            currentFrame = 0;
        }
    }
}
