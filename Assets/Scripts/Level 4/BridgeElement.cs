using System;
using UnityEngine;

public class BridgeElement : MonoBehaviour
{
    [SerializeField] private bool correctBridgeElement;

    private SpriteRenderer spriteRenderer;
    private PlayerDiamondUI playerDiamondUI;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // I only do this because i have 88 instances of BridgeElement.
            // and it would be exhausting to drag [SerializeField] component from engine to everyone
            if (playerDiamondUI == null)
            {
                playerDiamondUI = player.GetComponentInChildren<PlayerDiamondUI>();
                playerDiamondUI.OnWrongBridgeElement += PlayerDiamondUI_OnWrongBridgeElement;
            }

            if (correctBridgeElement)
            {
                // Indicate that this element is correct so player can memorize it more easily 
                spriteRenderer.color = Color.green;
            }
            else
            {
                playerDiamondUI.WrongBridgeElement();
            }
        }
    }

    private void PlayerDiamondUI_OnWrongBridgeElement(object sender, EventArgs e)
    {
        // Reset all previously indicated correct elements
        spriteRenderer.color = Color.white;
    }
}
