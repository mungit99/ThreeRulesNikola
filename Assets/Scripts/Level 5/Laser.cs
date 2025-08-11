using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private Vector2 moveDir;
    [SerializeField] private Vector2 laserDir;
    [SerializeField] private PlayerDiamondUI playerDiamondUI;

    private LineRenderer lineRenderer;
    private float maxLaserDistance = 20f;
    private float laserSpeed = 2f;
    private LayerMask layerMask;
    private Rigidbody2D rb;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;

        // Laser reacts only to walls and the player
        layerMask = LayerMask.GetMask("Player", "Wall");

        // Set Lasers width
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;

        rb = GetComponentInParent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        MoveLaser();
        FireLaser();
    }

    private void MoveLaser()
    {
        rb.MovePosition(rb.position + laserSpeed * Time.fixedDeltaTime * moveDir);
    }


    void FireLaser()
    {
        Vector2 origin = transform.position;
        RaycastHit2D hit = Physics2D.Raycast(origin, laserDir, maxLaserDistance, layerMask);

        // LineRenderer simply draws the laser’s line
        lineRenderer.SetPosition(0, origin);
        lineRenderer.SetPosition(1, hit.point);

        if (hit.collider.CompareTag("Player"))
        {
            // Laser hits the player
            playerDiamondUI.LaserHit();
        }
            
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Reverse laser's move direction upon hitting the wall collider
        moveDir *= -1;
    }
}
