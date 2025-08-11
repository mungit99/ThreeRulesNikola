using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    private void Awake()
    {
        playButton.onClick.AddListener(() =>
        {
            // Load the first level
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        });

        quitButton.onClick.AddListener(() =>
        {
            // Exit the application
            Application.Quit();
        });

    }
}
