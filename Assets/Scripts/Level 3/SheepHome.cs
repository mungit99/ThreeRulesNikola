using UnityEngine;

public class SheepHome : MonoBehaviour
{
    private int sheepCount;
    private int totalSheeps;

    void Awake()
    {
        // Count the number of sheep in the scene
        totalSheeps = GameObject.FindGameObjectsWithTag("Sheep").Length;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Sheep>() != null)
        {
            // Sheep enters the home
            sheepCount++;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Sheep>() != null)
        {
            // Sheep exits the home
            sheepCount--;
        }
    }

    public bool AreAllSheepsHome()
    {
        return sheepCount == totalSheeps;
    }
}
