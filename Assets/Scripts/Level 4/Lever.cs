using System;
using UnityEngine;

public class Lever : MonoBehaviour
{
    [SerializeField] private GameObject bridge;
    [SerializeField] private GameObject lavaCollisionOnBridge;
    [SerializeField] private Player player;
    [SerializeField] private LeverAnimation leverAnimation;

    private bool isBridgeOpen;
    private bool playerCanPool;


    private void Start()
    {
        player.OnInteract += Player_OnInteract;
    }

    private void Player_OnInteract(object sender, EventArgs e)
    {
        if (playerCanPool)
        {
            if (!isBridgeOpen)
            {
                // Open the bridge
                bridge.SetActive(true);
                lavaCollisionOnBridge.SetActive(false);
                isBridgeOpen = true;
                leverAnimation.OpenBridge();
            }
            else
            {
                // Close the bridge
                bridge.SetActive(false);
                lavaCollisionOnBridge.SetActive(true);
                isBridgeOpen = false;
                leverAnimation.CloseBridge();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            // Player is standing on the lever and can pull it
            playerCanPool = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            // Player leaves the lever and can no longer pull it
            playerCanPool = false;
        }
    }
}
