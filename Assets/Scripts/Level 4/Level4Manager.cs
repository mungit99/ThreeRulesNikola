using UnityEngine;

public class Level4Manager : LevelManager
{
    public static Level4Manager Instance { get; private set; }

    [SerializeField] private Player player;
    [SerializeField] private FinalBoss finalBossPrefab;
    [SerializeField] private HealthUp healthUpPrefab;
    [SerializeField] private Lever lever;

    private int currentDemonCount;
    private float healSpawnTime;
    private float healSpawnTimeStart = 15f;

    private void Awake()
    {
        Instance = this;
        healSpawnTime = healSpawnTimeStart;
        SetState(State.Instructions);

        // Count the total number of demons in the level
        currentDemonCount = GameObject.FindGameObjectsWithTag("Demon").Length;

        GameManager.Initialize();
    }

    private void Update()
    {
        healSpawnTime -= Time.deltaTime;
        if (healSpawnTime <= 0f)
        {
            // Spawn a healing component at a random position on the player's side of the battlefield
            healSpawnTime = healSpawnTimeStart;
            float xPoint = Random.Range(0.03f, 0.4f);
            float yPoint = Random.Range(0.03f, 0.94f);
            Vector3 viewportPosition = new Vector3(xPoint, yPoint, 0f);
            Vector3 worldPosition = Camera.main.ViewportToWorldPoint(viewportPosition);
            worldPosition.z = 0f;
            Instantiate(healthUpPrefab, worldPosition, Quaternion.identity);
        }
    }

    public Player GetPlayer()
    {
        return player;
    }

    public override bool CheckForFinish()
    {
        // In level 4, reaching the finish always completes the level
        return true;
    }

    public void KillDemon()
    {
        currentDemonCount--;
        if (currentDemonCount == 0)
        {
            // Spawn the Final Boss when all demons are killed
            SpawnFinalBoss();
        }
    }

    private void SpawnFinalBoss()
    {
        Vector3 viewportPosition = new Vector3(0.75f, 0.5f, 0f);
        Vector3 worldPosition = Camera.main.ViewportToWorldPoint(viewportPosition);
        worldPosition.z = 0f;
        FinalBoss finalBoss = Instantiate(finalBossPrefab, worldPosition, Quaternion.identity);
        finalBoss.SetPlayer(player);
    }

    public void EnableLever()
    {
        // Enables the lever once the Final Boss is defeated
        lever.gameObject.SetActive(true);
    }
}
