using UnityEngine;
using UnityEngine.UI;

public class InstructionsUI : MonoBehaviour
{
    [SerializeField] private Button readyButton;

    private void Awake()
    {
        // Pauses time until the player hits the ready button
        Time.timeScale = 0f;

        readyButton.onClick.AddListener(() =>
        {
            // Starts level and unpauses time
            LevelManager level = GameManager.GetLevel();
            level.SetState(LevelManager.State.GamePlay);
            Time.timeScale = 1f;

            // Player can only shoot in level 4
            Level4Manager level4 = level as Level4Manager;
            if (level4 != null)
            {
                level4.GetPlayer().CanShoot();
            }

            // Disables the instruction canvas and reveals the game scene to the player
            gameObject.SetActive(false);
        });
    }
}
