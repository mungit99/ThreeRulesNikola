using UnityEngine;

// This class handles components that change sprites for animation without any additional logic
public class SimpleSpriteAnimation : MonoBehaviour
{
    [SerializeField] private Sprite[] spriteArray;

    private SpriteRenderer spriteRenderer;
    private float frameRate = 0.15f;
    private int currentFrame = 0;
    private float timer = 0f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        // Changes the sprite for anymation every frameRate seconds
        if (timer >= frameRate)
        {
            timer = 0f;
            currentFrame = (currentFrame + 1) % spriteArray.Length;
            spriteRenderer.sprite = spriteArray[currentFrame];
        }
    }

}
