using UnityEngine;

public class LavaCollision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collider)
    {
        Player player = collider.GetComponent<Player>();
        if (player != null)
        {
            // Player touches lava - Game Over
            Level4Manager.Instance.GameOver();
        }
    }
}
