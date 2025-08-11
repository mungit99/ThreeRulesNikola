using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerBulletCountUI : MonoBehaviour
{
    [SerializeField] private Image bulletImageTemplate;
    [SerializeField] private Player player;
    [SerializeField] private PlayerBullet playerBulletPrefab;

    private List<Image> bulletImageList;
    private float bulletSpawnTime;
    private float startBulletSpawnTime = 1f;
    private int currentBulletCount = 0;
    private int maxBulletCount = 5;
    private bool isReloading;

    private void Awake()
    {
        bulletSpawnTime = startBulletSpawnTime;
        bulletImageList = new List<Image>();
    }

    private void Start()
    {
        player.OnShoot += Player_OnShoot;
    }

    private void Update()
    {
        if (currentBulletCount < maxBulletCount)
        {
            bulletSpawnTime -= Time.deltaTime;
            
            // Adds bullets that can be fired evety startBulletSpawnTime seconds,
            // and updates the player's bullet count display so the player can see how many bullets he have
            if (bulletSpawnTime <= 0)
            {
                bulletSpawnTime = startBulletSpawnTime;
                currentBulletCount++;
                Image bulletImage = Instantiate(bulletImageTemplate, transform);
                bulletImage.gameObject.SetActive(true);
                bulletImageList.Add(bulletImage);
            }
        }
    }

    private void Player_OnShoot(object sender, EventArgs e)
    {
        if (currentBulletCount > 0 && !isReloading)
        {
            //Fire bullet
            Vector3 mousePosition = GameInput.Instance.GetMousePosition();
            Vector3 playerBulletDirectionNormalized = (mousePosition - player.transform.position).normalized;
            PlayerBullet playerBullet = Instantiate(playerBulletPrefab, player.transform.position, Quaternion.identity);
            playerBullet.SetDirection(playerBulletDirectionNormalized);

            //Update bullet count visual
            Image bulletImage = bulletImageList[bulletImageList.Count - 1];
            bulletImageList.Remove(bulletImage);
            Destroy(bulletImage.gameObject);
            currentBulletCount--;

            //Relaod the gun (This way player can't spam bullets)
            StartCoroutine(Reload());
        }
    }

    private IEnumerator Reload()
    {
        // Reloading the gun takes time to prevent the player from spamming bullets
        isReloading = true;
        yield return new WaitForSeconds(0.75f);
        isReloading = false;
    }
}
