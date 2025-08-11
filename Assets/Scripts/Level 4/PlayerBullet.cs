using System.Collections;
using UnityEngine;

public class PlayerBullet : MonoBehaviour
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
        rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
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
        Demon demon = collision.GetComponent<Demon>();
        if (demon != null)
        {
            // Demon was hit by the player’s bullet
            Destroy(demon.gameObject);
            Destroy(gameObject);
            Level4Manager.Instance.KillDemon();
        }

        FinalBoss finalBoss = collision.GetComponent<FinalBoss>();
        if (finalBoss != null)
        {
            // Final Boss was hit by the player's bullet
            Destroy(gameObject);
            finalBoss.TakeDamage();
        }
    }
}
