using System.Collections.Generic;
using UnityEngine;

public class Level5Manager : LevelManager
{
    public static Level5Manager Instance { get; private set; }

    [SerializeField] private MemoryTaster[] memoryTasterArray;
    [SerializeField] private PlayerDiamondUI playerDiamondUI;
    [SerializeField] private Transform playerSpawnPlaceGreen;

    
    private HashSet<int> requiredPattern;
    private HashSet<int> currentPattern;
    private int memoryTasterCount = 6;

    private void Awake()
    {
        Instance = this;
        requiredPattern = new HashSet<int>();
        currentPattern = new HashSet<int>();
        SetState(State.Instructions);
        GameManager.Initialize();
    }

    public override bool CheckForFinish()
    {
        return playerDiamondUI.HasAllDiamonds();
    }

    public void SetMemoryPuzzle()
    {
        int curCount = memoryTasterCount;

        // Generates a random pattern with memoryTasterCount elements
        while (curCount > 0)
        {
            // Generate the next element that is not already in the pattern
            int nextMemoryTaster;
            do
            {
                nextMemoryTaster = Random.Range(0, 36);
            }
            while (requiredPattern.Contains(nextMemoryTaster));

            requiredPattern.Add(nextMemoryTaster);
            curCount--;
        }

        // Display the pattern to the player for a short period of time so they can memorize it
        foreach (int pass in requiredPattern)
        {
            memoryTasterArray[pass].ShowPuzzleForSomeTime();
        }
    }

    public bool CheckMemoryPuzzle()
    {
        if (requiredPattern.Count == 0)
        {
            return false;
        }
        bool ret = currentPattern.SetEquals(requiredPattern);

        // If the password is incorrect, reset the indicated green tasters pressed by the player to their original color.
        if (!ret)
        {
            foreach (int pass in currentPattern)
            {
                memoryTasterArray[pass].ClearPassword();
            }
        }

        currentPattern.Clear();
        requiredPattern.Clear();
        return ret;
    }

    public void AddMemoryTaster(int memoryTaster)
    {
        currentPattern.Add(memoryTaster);
    }

    public void RemoveMemoryTaster(int memoryTaster)
    {
        currentPattern.Remove(memoryTaster);
    }

    public bool IsMemoryPuzzleActive()
    {
        return requiredPattern.Count > 0;
    }
}
