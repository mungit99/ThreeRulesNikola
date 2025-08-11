using UnityEngine;
using UnityEngine.UI;
using System;

public class FinalBossHealthBar : MonoBehaviour
{
    [SerializeField] private Image healthBar;
    [SerializeField] private FinalBoss finalBoss;

    private int maxHealth = 8;
    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        finalBoss.OnDamageTaken += FinalBoss_OnDamageTaken;
    }

    private void FinalBoss_OnDamageTaken(object sender, EventArgs e)
    {
        currentHealth--;

        // Update the Final Boss’s health bar
        UpdateVisualHealthBar();
        
        if (currentHealth == 0)
        {
            // Upon defeating the Final Boss, enable the lever to open the bridge
            Destroy(finalBoss.gameObject);
            Level4Manager.Instance.EnableLever();
        }
    }

    private void UpdateVisualHealthBar()
    {
        healthBar.fillAmount = (float)currentHealth / maxHealth;
    }
}
