using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform player;

    private float speed = 2.6f;
    private Rigidbody2D rb;
    private int obstacleMask;
    private float sqrVissionRange = 25f;
    private bool isChasing;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        obstacleMask = LayerMask.GetMask("Obstacle");
    }

    private bool CanSeePlayer()
    {
        Vector2 direction = player.position - transform.position;

        // Squared distance is used to avoid calling Mathf.Sqrt() in every frame
        // Only calculate actual distance when player enters enemy vision range
        float sqrDistance = direction.sqrMagnitude;

        if (sqrDistance <= sqrVissionRange)
        {
            // Player is in enemy vission range
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, Mathf.Sqrt(sqrDistance), obstacleMask);
            if (hit.collider == null)
            {
                return true;
            }
        }
        return false;
    }

    private void FixedUpdate()
    {
        if (CanSeePlayer())
        {
            // Chase player
            Vector2 direction = (player.position - transform.position).normalized;
            rb.MovePosition(rb.position + speed * Time.fixedDeltaTime * direction);
            isChasing = true;
        }
        else
        {
            isChasing = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Player player = collision.collider.GetComponent<Player>();
        if (player != null)
        {
            // Player was caught by an enemy - Game Over
            GameManager.GetLevel().GameOver();
        }
    }

    public bool IsChasing()
    {
        return isChasing;
    }
}
