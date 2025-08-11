using System;
using UnityEngine;

public class FinalBoss : MonoBehaviour
{
    [SerializeField] DemonBullet demonBulletPrefab;
    [SerializeField] Skull skullPrefab;

    private Rigidbody2D rb;
    private Player player;
    private float shootTime;
    private float startShootTime = 1f;
    private float spawnSkullTime;
    private float startSpawnSkullTime = 1.5f;
    private float moveSpeed = 7f;
    private Vector2 moveDir;

    public event EventHandler OnDamageTaken;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnSkullTime = startSpawnSkullTime;

        // Set a random direction for the final boss
        int upOrDown = UnityEngine.Random.Range(0, 2);
        if (upOrDown == 0)
        {
            moveDir.y = 1;
        }
        else
        {
            moveDir.y = -1;
        }
    }

    public void TakeDamage()
    {
        OnDamageTaken?.Invoke(this, EventArgs.Empty);
    }

    private void Update()
    {
        shootTime -= Time.deltaTime;
        if (shootTime <= 0f)
        {
            shootTime = startShootTime;
            ShootPlayer();
        }

        spawnSkullTime -= Time.deltaTime;
        if (spawnSkullTime <= 0f)
        {
            spawnSkullTime = startSpawnSkullTime;
            SpawnSkull();
        }
    }

    private void FixedUpdate()
    {
        // Move Final Boss
        rb.MovePosition(rb.position + moveSpeed * Time.fixedDeltaTime * moveDir);
    }

    private void ShootPlayer()
    {
        //Final Boss shoots 3 bullets, one from top one from center and one from bottom position 
        DemonBullet demonBullet1 = Instantiate(demonBulletPrefab, transform.position, Quaternion.identity);
        DemonBullet demonBullet2 = Instantiate(demonBulletPrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity);
        DemonBullet demonBullet3 = Instantiate(demonBulletPrefab, transform.position + Vector3.down * 1.5f, Quaternion.identity);
        Vector2 demonBulletDirectionNormalized = (player.transform.position - transform.position).normalized;
        demonBullet1.SetDirection(demonBulletDirectionNormalized);
        demonBullet2.SetDirection(demonBulletDirectionNormalized);
        demonBullet3.SetDirection(demonBulletDirectionNormalized);
    }

    public void SetPlayer(Player player)
    {
        this.player = player;
    }

    private void SpawnSkull()
    {
        // Set the skull’s X position on the player’s side of the battlefield
        float xPoint = UnityEngine.Random.Range(0.05f, 0.4f);

        // Set the skull’s Y position to be above or below the screen
        float yPoint = UnityEngine.Random.Range(0f, 1f);
        Vector2 skullDirection;
        if (yPoint < 0.5f)
        {
            // Set skull's position slightly below the screen
            yPoint = -0.02f;
            skullDirection = Vector2.up;
        }
        else
        {
            // Set skull’s position slightly above the screen
            yPoint = 1.02f;
            skullDirection = Vector2.down;
        }

        // Spawn Skull
        Vector3 viewportPosition = new Vector3(xPoint, yPoint, 0f);
        Vector3 worldPosition = Camera.main.ViewportToWorldPoint(viewportPosition);
        worldPosition.z = 0f;
        Skull skull = Instantiate(skullPrefab, worldPosition, Quaternion.identity);
        skull.SetDirection(skullDirection);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("OutsideCollider"))
        {
            // Reverse the Final Boss's direction upon hitting the outer collider
            moveDir.y *= -1;
        }
    }
}
