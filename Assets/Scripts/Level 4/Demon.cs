using UnityEngine;

public class Demon : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private DemonBullet demonBulletPrefab;

    private Rigidbody2D rb;
    private float shootTime;
    private float startShootTime = 2f;
    private Vector2 moveDir;
    private float moveSpeed = 4f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Set a random delay before each demon starts shooting, so they don’t fire bullets simultaneously
        shootTime = Random.Range(0.5f, 2.5f);

        // Set a random direction for the demon to start moving
        int upOrDown = Random.Range(0, 2);
        if (upOrDown == 0)
        {
            moveDir.y = 1;
        }
        else
        {
            moveDir.y = -1;
        }
    }

    private void Update()
    {
        shootTime -= Time.deltaTime;
        if (shootTime <= 0)
        {
            shootTime = startShootTime;
            ShootPlayer();
        }
    }

    private void FixedUpdate()
    {
        // Move Demon
        rb.MovePosition(rb.position + moveSpeed * Time.fixedDeltaTime * moveDir);
    }

    private void ShootPlayer()
    {
        DemonBullet demonBullet = Instantiate(demonBulletPrefab, transform.position, Quaternion.identity);
        Vector2 demonBulletDirectionNormalized = (player.position - transform.position).normalized;
        demonBullet.SetDirection(demonBulletDirectionNormalized);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Reverse the demon’s direction upon hitting the outer collider
        moveDir *= -1;
    }
}
