using UnityEngine;

public class Level1Manager : LevelManager
{
    public static Level1Manager Instance { get; private set; }
    
    private int totalCoins;
    private int currentCoinsCount = 0;
    private float startTime = 60f;
    private float currentTime;

    private void Awake()
    {
        Instance = this;

        // Count the total number of coins in the level
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;

        state = State.Instructions;
        currentTime = startTime;

        // We call this function to trigger the static constructor,
        // allowing our GameManager to subscribe to the scene loading event.
        // This ensures the GameManager obtains a reference to the current level.
        // We call this from every level so that if a level is run directly from the editor,
        // the current level is always set in the GameManager.
        // Since this function does nothing, it won’t cause multiple subscriptions.
        // This function exists because our GameManager is a static class and does not live in the scene hierarchy.
        // Since it doesn’t exist in the scene hierarchy, 
        // the constructor won’t be called unless another script 'touches' this class.
        // Regardless of how many times this function is called, the static constructor runs only once,
        // on the first call to Initialize().
        GameManager.Initialize();
    }

    private void Update()
    {
        if (state == State.GamePlay)
        {
            currentTime -= Time.deltaTime;
            if (currentTime < 0)
            {
                GameManager.GetLevel().GameOver();
            }
        }
    }

    public void CoinsIncrease()
    {
        currentCoinsCount++;
    }

    public float GetTimeNormalized()
    {
        return 1 - currentTime / startTime;
    }

    public override bool CheckForFinish()
    {
        return currentCoinsCount == totalCoins;
    }
}
