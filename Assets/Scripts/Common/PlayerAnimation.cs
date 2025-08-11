using System;
using System.Collections;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] private Sprite[] upSpriteArray;
    [SerializeField] private Sprite[] downSpriteArray;
    [SerializeField] private Sprite[] leftSpriteArray;
    [SerializeField] private Sprite[] rightSpriteArray;
    [SerializeField] private Sprite idleUp;
    [SerializeField] private Sprite idleDown;
    [SerializeField] private Sprite idleLeft;
    [SerializeField] private Sprite idleRight;
    [SerializeField] private Player player;

    public enum Direction
    {
        Up,
        Down,
        Left,
        Right,
    }

    private Direction facingDirection;
    private SpriteRenderer spriteRenderer;
    private float frameRate = 0.1f;
    private int currentFrameUp = 0;
    private int currentFrameDown = 0;
    private int currentFrameLeft = 0;
    private int currentFrameRight = 0;
    private float timer = 0.1f;
    private float flashDuration = 0.125f;
    private Color originalColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = idleDown;
        facingDirection = Direction.Down;
        originalColor = spriteRenderer.color;
    }

    private void Start()
    {
        player.OnDamageTaken += Player_OnDamageTaken;
        player.OnHeal += Player_OnHeal;
    }

    private void Player_OnDamageTaken(object sender, EventArgs e)
    {
        StartCoroutine(FlashAnimation(Color.red));
    }

    private void Player_OnHeal(object sender, EventArgs e)
    {
        StartCoroutine(FlashAnimation(Color.green));
    }

    private void Update()
    {
        //Set the direction the player will face, giving priority to Up and Down over Left and Right
        SetFacingDirection();

        if (player.IsWalking())
        {
            switch (facingDirection)
            {
                case Direction.Up:
                    UpAnimation();
                    break;
                case Direction.Down:
                    DownAnimation();
                    break;
                case Direction.Left:
                    LeftAnimation();
                    break;
                case Direction.Right:
                    RightAnimation();
                    break;
            }
        }
        else
        {
            switch (facingDirection)
            {
                case Direction.Up:
                    spriteRenderer.sprite = idleUp;
                    break;
                case Direction.Down:
                    spriteRenderer.sprite = idleDown;
                    break;
                case Direction.Left:
                    spriteRenderer.sprite = idleLeft;
                    break;
                case Direction.Right:
                    spriteRenderer.sprite = idleRight;
                    break;
            }
            timer = 0f;
            currentFrameUp = 0;
            currentFrameDown = 0;
            currentFrameLeft = 0;
            currentFrameRight = 0;
            timer = 0.1f;
        }
    }

    public void SetFacingDirection()
    {
        Vector2 playerLastDirection = player.GetLastDirection();
        if (playerLastDirection.y > 0)
        {
            facingDirection = Direction.Up;
        }
        else if (playerLastDirection.y < 0)
        {
            facingDirection = Direction.Down;
        }
        else if (playerLastDirection.x > 0)
        {
            facingDirection = Direction.Right;
        }
        else if (playerLastDirection.x < 0)
        {
            facingDirection = Direction.Left;
        }
    }

    private void UpAnimation()
    {
        // Animate player moving up
        timer += Time.deltaTime;
        if (timer >= frameRate)
        {
            timer = 0f;
            spriteRenderer.sprite = upSpriteArray[currentFrameUp];
            currentFrameUp = (currentFrameUp + 1) % upSpriteArray.Length;
        }
    }

    private void DownAnimation()
    {
        // Animate player moving down
        timer += Time.deltaTime;
        if (timer >= frameRate)
        {
            timer = 0f;
            spriteRenderer.sprite = downSpriteArray[currentFrameDown];
            currentFrameDown = (currentFrameDown + 1) % downSpriteArray.Length;
        }
    }

    private void LeftAnimation()
    {
        // Animate player moving left
        timer += Time.deltaTime;
        if (timer >= frameRate)
        {
            timer = 0f;
            spriteRenderer.sprite = leftSpriteArray[currentFrameLeft];
            currentFrameLeft = (currentFrameLeft + 1) % leftSpriteArray.Length;
        }
    }

    private void RightAnimation()
    {
        // Animate player moving right
        timer += Time.deltaTime;
        if (timer >= frameRate)
        {
            timer = 0f;
            spriteRenderer.sprite = rightSpriteArray[currentFrameRight];
            currentFrameRight = (currentFrameRight + 1) % rightSpriteArray.Length;
        }
    }

    private IEnumerator FlashAnimation(Color flashColor)
    {
        // Animates the player getting hurt with a flashing red effect
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashDuration);
        spriteRenderer.color = originalColor;
    }
    
}
