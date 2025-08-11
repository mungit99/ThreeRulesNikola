using UnityEngine;

public class Finish : MonoBehaviour
{
    [SerializeField] private GameObject levelNotFinishedUI;

    private void Awake()
    {
        levelNotFinishedUI.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player enters finish component

            // Check if the player can finish the level
            // If the player can finish the level, the GameManager will change the scene to next level
            // Each level has its own CheckForFinishLevel method, as each level follows different rules
            // GameManager keeps track of the current level being played
            if (!GameManager.CheckForFinishLevel())
            {
                // Rules were not followed,
                // Display a message that the rules weren’t followed, and the player can’t finish the level yet
                levelNotFinishedUI.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // When the player leaves, stop displaying the message 
            levelNotFinishedUI.SetActive(false);
        }
    }

}
