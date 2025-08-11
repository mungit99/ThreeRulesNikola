using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinalScene : MonoBehaviour
{
    [SerializeField] Button mainMenuButton;
    [SerializeField] Button quitButton;

    private void Awake()
    {
        mainMenuButton.onClick.AddListener(() =>
        {
            // Load Main Menu Scene
            SceneManager.LoadScene(0);
        });

        quitButton.onClick.AddListener(() =>
        {
            // Exit the application
            Application.Quit();
        });
    }
}
