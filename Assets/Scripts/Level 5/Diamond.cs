using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Diamond : MonoBehaviour
{
    [SerializeField] private Colors.Type color;
    [SerializeField] private PlayerDiamondUI playerDiamondUI;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player picks up a diamond
            playerDiamondUI.AddDiamond(color);
            Destroy(gameObject);
        }
    }

    public void SetPlayerDiamondUI(PlayerDiamondUI playerDiamondUI)
    {
        this.playerDiamondUI = playerDiamondUI;
    }

    public void SetColor(Colors.Type color)
    {
        this.color = color;
    }
}
