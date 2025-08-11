using UnityEngine.UI;
using UnityEngine;
using System;

public class PlayerDiamondUI : MonoBehaviour
{
    [SerializeField] private Image greenDiamondImage;
    [SerializeField] private Image redDiamondImage;
    [SerializeField] private Image blueDiamondImage;
    [SerializeField] private Transform blueDiamondSpawnPlace;
    [SerializeField] private Transform greenDiamondSpawnPlace;
    [SerializeField] private Transform playerSpawnPlaceAfterLaserHit;
    [SerializeField] private Transform playerSpawnPlaceAfterWrongBridgeElement;
    [SerializeField] private Diamond blueDiamondPrefab;
    [SerializeField] private Diamond greenDiamondPrefab;
    [SerializeField] private Player player;

    private int diamondCount;
    private int totalDiamondCount = 3;

    public event EventHandler OnWrongBridgeElement;

    private void Awake()
    {
        // Set visibility of collected diamonds to false at the start
        greenDiamondImage.enabled = false;
        redDiamondImage.enabled = false;
        blueDiamondImage.enabled = false;
    }

    public void AddDiamond(Colors.Type color)
    {
        diamondCount++;

        // Set visibility of collected diamond to true at picking it up
        switch (color)
        {
            case Colors.Type.Green:
                greenDiamondImage.enabled = true;
                break;
            case Colors.Type.Blue:
                blueDiamondImage.enabled = true;
                break;
            case Colors.Type.Red:
                redDiamondImage.enabled = true;
                break;
        }
    }

    public void LaserHit()
    {
        // Player is hit by the laser

        if (blueDiamondImage.enabled)
        {
            // If the player has the blue diamond, he will lose only the blue diamond,
            // since that is the one they were trying to collect.
            // Also spawns a new blue diamond at the correct location.
            diamondCount--;
            blueDiamondImage.enabled = false;
            Diamond blueDiamond = Instantiate(blueDiamondPrefab, blueDiamondSpawnPlace.position, Quaternion.identity);
            blueDiamond.SetPlayerDiamondUI(this);
            blueDiamond.SetColor(Colors.Type.Blue);
        }

        // On laser hit, player’s position resets near the Blue Diamond room
        player.SetPosition(playerSpawnPlaceAfterLaserHit);
    }

    public bool HasAllDiamonds()
    {
        return diamondCount == totalDiamondCount;
    }

    public void WrongBridgeElement()
    {
        // Player steps on a wrong bridge element
        if (greenDiamondImage.enabled)
        {
            // If the player has the green diamond, he will lose only the green diamond,
            // since that is the one they were trying to collect.
            // Also spawns a new green diamond at the correct location.
            diamondCount--;
            greenDiamondImage.enabled = false;
            Diamond greenDiamond = Instantiate(greenDiamondPrefab, greenDiamondSpawnPlace.position, Quaternion.identity);
            greenDiamond.SetPlayerDiamondUI(this);
            greenDiamond.SetColor(Colors.Type.Green);
        }

        // On stepping on a wronge bridge element, player’s position resets near the green diamond room
        player.SetPosition(playerSpawnPlaceAfterWrongBridgeElement);

        // Resets indicators for correct bridge elements
        OnWrongBridgeElement?.Invoke(this, EventArgs.Empty);
    }
}
