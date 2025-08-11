using UnityEngine;

public class Grass : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Sheep sheep = collision.GetComponent<Sheep>();
        if (sheep != null)
        {
            // Sheep steps on the grass
            sheep.Eat();
            Destroy(gameObject);
        }
    }
}
