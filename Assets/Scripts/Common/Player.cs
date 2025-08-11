using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private float moveSpeed = 4f;
    private Rigidbody2D rb;
    private HashSet<Colors.Type> keySet;
    private bool canShoot;
    private Vector2 lastDirection;
    private bool isWalking;
    private bool isInvincible;
    private float invincibleDuration = 0.625f;

    public event EventHandler OnShoot;
    public event EventHandler OnDamageTaken;
    public event EventHandler OnHeal;
    public event EventHandler OnInteract;


    private void Awake()
    {
        keySet = new HashSet<Colors.Type>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // Subscribe to input event
        GameInput.Instance.OnInteractPerformed += GameInput_OnInteractPerformed;
        GameInput.Instance.OnShootPerformed += GameInput_OnShootPerformed;
    }

    private void GameInput_OnInteractPerformed(object sender, EventArgs e)
    {
        OnInteract?.Invoke(this, EventArgs.Empty);
    }

    private void GameInput_OnShootPerformed(object sender, EventArgs e)
    {
        if (canShoot)
        {
            OnShoot?.Invoke(this, EventArgs.Empty);
        }
    }

    private void FixedUpdate()
    {
        Vector2 inputVector = GameInput.Instance.GetVectorNormalized();
        if (inputVector != Vector2.zero)
        {
            // Move Player
            lastDirection = inputVector.normalized;
            rb.MovePosition(rb.position + moveSpeed * Time.fixedDeltaTime * lastDirection);
            isWalking = true;
        }
        else
        {
            isWalking = false;
        }
    }

    public void AddKey(Colors.Type keyType)
    {
        keySet.Add(keyType);
    }

    public bool HasKey(Colors.Type keyType)
    {
        return keySet.Contains(keyType);
    }

    public void RemoveKey(Colors.Type keyType)
    {
        keySet.Remove(keyType);
    }

    public void CanShoot()
    {
        canShoot = true;
    }

    public bool IsWalking()
    {
        return isWalking;
    }

    public Vector2 GetLastDirection()
    {
        return lastDirection;
    }

    public bool IsInvincible()
    {
        return isInvincible;
    }

    private IEnumerator MakePlayerInvincible()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibleDuration);
        isInvincible = false;
    }

    public void TakeDamage()
    {
        StartCoroutine(MakePlayerInvincible());
        OnDamageTaken?.Invoke(this, EventArgs.Empty);
    }

    public void Heal()
    {
        OnHeal?.Invoke(this, EventArgs.Empty);
    }

    public void SetPosition(Transform transform)
    {
        rb.position = transform.position;
    }
}
