using UnityEngine;
using System;

public class CheckMemoryPuzzle : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] private Sprite buttonPressed;
    [SerializeField] private Sprite buttonNotPressed;
    [SerializeField] private GameObject memoryPuzzleLock;
    [SerializeField] private StartMemoryPuzzle startMemoryPuzzle;

    private bool isPressed;
    private SpriteRenderer spriteRenderer;
    private bool canPlayerPressButton;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        player.OnInteract += Player_OnInteract;
    }

    private void Player_OnInteract(object sender, EventArgs e)
    {
        if (canPlayerPressButton && !isPressed)
        {
            if (Level5Manager.Instance.CheckMemoryPuzzle())
            {
                // Pattern is correct, set button to pressed so it can't be pressed again and open the lock
                spriteRenderer.sprite = buttonPressed;
                isPressed = true;
                Destroy(memoryPuzzleLock);
            }
            else
            {

                startMemoryPuzzle.WrongPassword();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player is standing on button and can press it
            canPlayerPressButton = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player left, and can't press button anymore
            canPlayerPressButton = false;
        }
    }
}
