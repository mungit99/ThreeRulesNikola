using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    [SerializeField] private Image healthBar;
    [SerializeField] private Player player;

    private int maxHealth = 4;
    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        player.OnDamageTaken += Player_OnDamageTaken;
        player.OnHeal += Player_OnHeal;
    }

    private void Player_OnDamageTaken(object sender, EventArgs e)
    {
        // Player was hit by a demon’s bullet

        currentHealth--;

        // Updates the visual health bar to show the player's current health
        UpdateVisualHealthBar();
        if (currentHealth == 0)
        {
            // Player lost all health - Game Over
            GameManager.GetLevel().GameOver();
        }
    }

    private void Player_OnHeal(object sender, EventArgs e)
    {
        // Player picked up a HealthUp component

        if (currentHealth < maxHealth)
        {
            currentHealth++;

            // Updates the visual health bar to show the player's current health
            UpdateVisualHealthBar();
        }
    }

    private void UpdateVisualHealthBar()
    {
        healthBar.fillAmount = (float)currentHealth / maxHealth;
    }
}
