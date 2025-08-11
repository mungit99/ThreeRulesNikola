using UnityEngine;

public class Bug : Animal
{
    [SerializeField] Colors.Type color;
    [SerializeField] private Transform player;

    private float speed = 1f;
    private Rigidbody2D rb;
    private int obstacleMask;
    private float sqrVissionRange = 20f;
    private bool isWalking;
    private float xDir;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        obstacleMask = LayerMask.GetMask("Obstacle");
    }

    private bool CanSeePlayer()
    {
        Vector2 direction = player.position - transform.position;

        // Squared distance is used to avoid calling Mathf.Sqrt() in every frame
        // Only calculate actual distance when player enters bugs vision range
        float sqrDistance = direction.sqrMagnitude;

        if (sqrDistance <= sqrVissionRange)
        {
            // Player is in bugs vission range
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
            // Follow player
            Vector2 direction = (player.position - transform.position).normalized;
            rb.MovePosition(rb.position + speed * Time.fixedDeltaTime * direction);
            xDir = direction.x;
            isWalking = true;
        }
        else
        {
            isWalking = false;
        }
    }
    
    public Colors.Type GetColor()
    {
        return color;
    }

    public override bool IsWalking()
    {
        return isWalking;
    }

    public override float HorizontalDirection()
    {
        return xDir;
    }
}
