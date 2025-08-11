using System;
using UnityEngine;

public class StartMemoryPuzzle : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private Sprite buttonPressed;
    [SerializeField] private Sprite buttonNotPressed;

    private SpriteRenderer spriteRenderer;
    private bool canPlayerPressButton;
    private bool isPressed;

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
        // Player pressed E
        if (canPlayerPressButton && !isPressed)
        {
            // If player is allowed to press and the button isn't already pressed,
            // start memory puzzle and update button state
            Level5Manager.Instance.SetMemoryPuzzle();
            isPressed = true;
            spriteRenderer.sprite = buttonPressed;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player is standing on a button and can press it
            canPlayerPressButton = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player leaves the button and can no longer press it
            canPlayerPressButton = false;
        }
    }

    public void WrongPassword()
    {
        spriteRenderer.sprite = buttonNotPressed;
        isPressed = false;
    }

}
