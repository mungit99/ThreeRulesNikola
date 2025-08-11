using System;
using UnityEngine;

public class Lock : MonoBehaviour
{
    [SerializeField] private Colors.Type color;
    [SerializeField] private Player player;
    private bool playerCanUnlock;

    private void Start()
    {
        player.OnInteract += Player_OnInteract;
    }

    private void Player_OnInteract(object sender, EventArgs e)
    {
        if (playerCanUnlock && player.HasKey(color))
        {
            // Player is touching the lock and has the correct key
            Destroy(gameObject);
            player.RemoveKey(color);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<Player>() != null)
        {
            // Player is touching the lock and can unlock it with a key
            playerCanUnlock = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<Player>() != null)
        {
            // Player is no longer touching the lock and cannot unlock it, even with a key
            playerCanUnlock = false;
        }
    }
}
