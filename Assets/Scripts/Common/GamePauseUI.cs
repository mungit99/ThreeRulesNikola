using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamePauseUI : MonoBehaviour
{

    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button resumeButton;

    private bool isPaused;

    private void Awake()
    {
        resumeButton.onClick.AddListener(() =>
        {
            // Resumes the game
            Time.timeScale = 1f;
            Hide();
        });

        mainMenuButton.onClick.AddListener(() =>
        {
            // Load Main Menu Scene
            Hide();
            SceneManager.LoadScene(0);
        });
    }

    private void Start()
    {
        GameInput.Instance.OnPausePerformed += GameInput_OnPausePerformed;
        Hide();
    }

    private void GameInput_OnPausePerformed(object sender, EventArgs e)
    {
        if (isPaused)
        {
            Time.timeScale = 1f;
            isPaused = false;
            Hide();
        }
        else
        {
            Time.timeScale = 0f;
            isPaused = true;
            Show();
        }
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
}
