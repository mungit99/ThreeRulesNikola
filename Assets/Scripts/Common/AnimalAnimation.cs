using UnityEngine;

public class AnimalAnimation : MonoBehaviour
{
    private SpriteRenderer spriteRenderer; 
    [SerializeField] private Sprite[] walkSpriteArray;
    [SerializeField] private Sprite idleSprite;
    [SerializeReference] private Animal animal;   

    private float frameRate = 0.1f;
    private int currentFrame = 0;
    private float timer = 0.1f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = idleSprite;
    }

    private void Update()
    {
        if (animal.IsWalking())
        {
            timer += Time.deltaTime;
            if (timer >= frameRate)
            {
                // Set next sprite
                timer = 0f;
                currentFrame = (currentFrame + 1) % walkSpriteArray.Length;
                spriteRenderer.sprite = walkSpriteArray[currentFrame];
            }
            if (animal.HorizontalDirection() > 0f)
            {
                // Face right side
                spriteRenderer.flipX = true;
            }
            else
            {
                // Face left side
                spriteRenderer.flipX = false;
            }
        }
        else
        {
            // Animal is standing still
            spriteRenderer.sprite = idleSprite;
            timer = 0.1f;
            currentFrame = 0;
        }
    }
}
