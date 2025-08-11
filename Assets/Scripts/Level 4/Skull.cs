using System.Collections;
using UnityEngine;

public class Skull : MonoBehaviour
{
    private Rigidbody2D rb;
    private float lifeSpan = 2f;
    private Vector2 direction;
    private float moveSpeed = 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        StartCoroutine(DestroySelfAfterTime());
    }

    private void FixedUpdate()
    {
        // Move Skull
        rb.MovePosition(rb.position + moveSpeed * Time.fixedDeltaTime * direction);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player != null)
        {
            // Skull hit the player
            player.TakeDamage();
        }
    }

    private IEnumerator DestroySelfAfterTime()
    {
        // We destroy skulls after a certain time to prevent too many from accumulating in the scene,
        // which can hurt performance
        yield return new WaitForSeconds(lifeSpan);
        Destroy(gameObject);
    }

    public void SetDirection(Vector2 direction)
    {
        this.direction = direction;
    }
}
