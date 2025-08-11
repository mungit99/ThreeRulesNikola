using UnityEngine;

public class Level3Manager : LevelManager
{
    public static Level3Manager Instance { get; private set; }

    [SerializeField] private Sheep[] sheepArray;
    [SerializeField] private SheepHome sheepHome;


    private void Awake()
    {
        Instance = this;
        SetState(State.Instructions);
        GameManager.Initialize();
    }

    public override bool CheckForFinish()
    {
        //Check if all sheeps are fed
        foreach (Sheep sheep in sheepArray)
        {
            if (!sheep.IsFed())
            {
                return false;
            }
        }

        //Check if all sheeps are home
        if (!sheepHome.AreAllSheepsHome())
        {
            return false;
        }

        return true;
    }
}
