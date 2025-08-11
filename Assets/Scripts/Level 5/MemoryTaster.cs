using System;
using System.Collections;
using UnityEngine;

public class MemoryTaster : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private int position;

    private SpriteRenderer spriteRenderer;
    private bool isPlayerStandingOn;
    private bool active;
    private float showPuzzleTimer = 0.5f;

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
        if (isPlayerStandingOn && Level5Manager.Instance.IsMemoryPuzzleActive())
        {
            // Player pressed E to interact, triggering a taster state and pattern change
            if (active)
            {
                // Removes an element from the current pattern and stops indicating that the taster is selected
                spriteRenderer.color = Color.white;
                Level5Manager.Instance.RemoveMemoryTaster(position);
            }
            else
            {
                // Adds an element to the current pattern and indicates that the taster is selected
                spriteRenderer.color = Color.green;
                Level5Manager.Instance.AddMemoryTaster(position);
            }
            active = !active;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player is standing on taster
            isPlayerStandingOn = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player is not standing on taster
            isPlayerStandingOn = false;
        }
    }

    public void ShowPuzzleForSomeTime()
    {
        StartCoroutine(ShowPuzzleForSomeTimeCoroutine());
    }

    private IEnumerator ShowPuzzleForSomeTimeCoroutine()
    {
        // Display pattern for a short period of time for player to memorize it
        spriteRenderer.color = Color.green;
        yield return new WaitForSeconds(showPuzzleTimer);
        spriteRenderer.color = Color.white;
    }

    public void ClearPassword()
    {
        spriteRenderer.color = Color.white;
    }
}
