using System.Collections;
using UnityEngine;

public class DemonBullet : MonoBehaviour
{
    private float moveSpeed = 8f;
    private Rigidbody2D rb;
    private Vector2 direction;
    private float lifeSpan = 2f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(DestroyAfterTime());
    }

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection;
    }

    private void FixedUpdate()
    {
        // Move Bullet
        rb.MovePosition(rb.position + moveSpeed * Time.fixedDeltaTime * direction);
    }

    private IEnumerator DestroyAfterTime()
    {
        // We destroy bullets after a certain time to prevent too many from accumulating in the scene,
        // which can hurt performance
        yield return new WaitForSeconds(lifeSpan);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null && !player.IsInvincible())
        {
            // Bullet hit the player
            player.TakeDamage();
            Destroy(gameObject);
        }
    }
}
