using UnityEngine;

public class Key : MonoBehaviour
{

    [SerializeField] private Colors.Type color;

    void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player picks up the key
            player.AddKey(color);
            Destroy(gameObject);
        }
    }
}
