using UnityEngine;

public class Level2Manager : LevelManager
{
    public static Level2Manager Instance { get; private set; }

    [SerializeField] private BugHome[] bugHomeArray;
    [SerializeField] private CloseDoorCheck[] closeDoorCheckArray;

    private void Awake()
    {
        Instance = this;
        SetState(State.Instructions);
        GameManager.Initialize();
    }
    
    public override bool CheckForFinish()
    {
        //Check if all bugs are in their homes
        foreach (BugHome bugHome in bugHomeArray)
        {
            if (!bugHome.IsCorrectBugHome())
            {
                return false;
            }
        }

        //Check if all doors are closed
        foreach (CloseDoorCheck closeDoorCheck in closeDoorCheckArray)
        {
            if (!closeDoorCheck.IsClosed())
            {
                return false;
            }
        }

        return true;
    }
}
