using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Player picks up a coin
            Level1Manager.Instance.CoinsIncrease();
            Destroy(gameObject);
        }
    }
}
