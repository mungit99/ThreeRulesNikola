using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private Button restartLevelButton;
    [SerializeField] private Button mainMenuButton;

    private void Awake()
    {
        restartLevelButton.onClick.AddListener(() =>
        {
            // Reload the current scene to restart the level
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });

        mainMenuButton.onClick.AddListener(() =>
        {
            // Load Main Menu Scene
            SceneManager.LoadScene(0);
        });
    }
}
