using UnityEngine;
using UnityEngine.UI;

public class Sheep : Animal
{
    [SerializeField] private Transform player;
    [SerializeField] private Image progressBar;

    private float speed = 2f;
    private Rigidbody2D rb;
    private int obstacleMask;
    private float sqrVissionRange = 5f;
    private int grassEaten;
    private int requiredGrassEaten = 4;
    private bool isWalking;
    private float horizontalDirection;

    private void Awake()
    {
        progressBar.fillAmount = 0f;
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
            // Player is in sheep vission range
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
            // Move Sheep
            Vector2 direction = (transform.position - player.position).normalized;
            rb.MovePosition(rb.position + speed * Time.fixedDeltaTime * direction);
            horizontalDirection = direction.x;
            isWalking = true;
        }
        else
        {
            isWalking = false;
        }
    }

    public void Eat()
    {
        if (grassEaten < requiredGrassEaten)
        {
            grassEaten++;

            // Update the visual progress bar for the sheep’s eating
            progressBar.fillAmount = (float)grassEaten / requiredGrassEaten;
        }
    }

    public bool IsFed()
    {
        return grassEaten == requiredGrassEaten;
    }

    public override bool IsWalking()
    {
        return isWalking;
    }

    public override float HorizontalDirection()
    {
        return horizontalDirection;
    }
}
