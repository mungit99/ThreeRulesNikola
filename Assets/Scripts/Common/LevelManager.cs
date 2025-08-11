using UnityEngine;

// This class was created so that the GameManager can hold a reference to a level, regardless of which one it is
// All level classes extend this base class
public abstract class LevelManager : MonoBehaviour
{

    [SerializeField] private GameObject gameOverUI;

    public enum State
    {
        Instructions,
        GamePlay,
        GameOver,
    }

    protected State state;

    public abstract bool CheckForFinish();

    public void GameOver()
    {
        SetState(State.GameOver);
        gameOverUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void SetState(State newState)
    {
        state = newState;
    }
}
