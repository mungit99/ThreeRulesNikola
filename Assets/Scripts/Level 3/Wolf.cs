using UnityEngine;
using UnityEngine.UI;

public class Wolf : Animal
{
    [SerializeField] private Transform[] sheepArray;
    [SerializeField] private Transform player;
    [SerializeField] private Image warningImage;

    private float speed = 2.6f;
    private Rigidbody2D rb;
    private int obstacleMask;
    private float sqrVissionRange = 10f;
    private bool isWalking;
    private float horizontalDirection;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        obstacleMask = LayerMask.GetMask("Obstacle");
    }

    private Vector2 CanSeePray(Transform sheep, out float distance)
    {
        Vector2 direction = sheep.position - transform.position;

        // Squared distance is used to avoid calling Mathf.Sqrt() in every frame
        // Only calculate actual distance when pray enters wolf vision range
        float sqrDistance = direction.sqrMagnitude;

        if (sqrDistance <= sqrVissionRange)
        {
            // Pray is in wolf vission range
            distance = Mathf.Sqrt(sqrDistance);
            direction = direction.normalized;
            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, obstacleMask);
            if (hit.collider == null)
            {
                return direction;
            }
        }
        distance = 0;
        return Vector2.zero;
    }

    private void FixedUpdate()
    {
        float minDistance = 5f;
        Vector2 direction = Vector2.zero;

        //Find closest visible sheep
        foreach (Transform sheep in sheepArray)
        {
            Vector2 sheepDirection = CanSeePray(sheep, out float sheepDistance);
            if (sheepDirection != Vector2.zero && sheepDistance < minDistance)
            {
                direction = sheepDirection;
                minDistance = sheepDistance;
            }
        }

        //Check if player is closer
        Vector2 playerDirection = CanSeePray(player, out float playerDistance);
        if (playerDirection != Vector2.zero && playerDistance < minDistance)
        {
            direction = playerDirection;
            minDistance = playerDistance;
        }

        if (direction != Vector2.zero)
        {
            //Chase after closest pray
            rb.MovePosition(rb.position + speed * Time.fixedDeltaTime * direction);
            isWalking = true;
            horizontalDirection = direction.x;
        }
        else
        {
            isWalking = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<Sheep>() != null || collision.collider.GetComponent<Player>() != null)
        {
            // Wolf caught the player or a sheep - Game Over
            GameManager.GetLevel().GameOver();
        }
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
