using UnityEngine;

public class HealthUp : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player steps on the HealthUp
            player.Heal();
            Destroy(gameObject);
        }
    }
}
