using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameManager
{
    private static LevelManager level;

    static GameManager()
    {
        SceneManager.sceneLoaded += SceneManager_OnSceneLoaded;
    }

    private static void SceneManager_OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // This runs every time the scene is loaded
        level = Object.FindObjectOfType<LevelManager>();
    }

    public static void Initialize()
    {
        // This ensures the class is touched so the static constructor runs
    }

    private static void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }


    public static bool CheckForFinishLevel()
    {
        if (level.CheckForFinish())
        {
            NextLevel();
            return true;
        }
        return false;
    }

    public static LevelManager GetLevel()
    {
        return level;
    }

}
