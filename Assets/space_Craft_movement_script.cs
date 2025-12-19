using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class space_Craft_movement_script : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float rotationSpeed = 720f; // degrees per second
    public float xMin = -8f, xMax = 8f, yMin = -4.5f, yMax = 4.5f;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint; // Optional: assign a child transform for spawn position
    public float fireRate = 0.2f;
    private float fireCooldown = 0f;

    void Update()
    {
        // Rotate to face the mouse cursor (smooth)
        Vector3 mouseScreen = Input.mousePosition;
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 mouseWorld = cam.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, cam.transform.position.z * -1f));
            Vector3 dir = mouseWorld - transform.position;
            dir.z = 0f;
            if (dir.sqrMagnitude > 0.0001f)
            {
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
                Quaternion targetRot = Quaternion.Euler(0f, 0f, angle);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            }
        }

        // WASD movement in world axes (not relative to facing)
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right
        float moveY = Input.GetAxisRaw("Vertical");   // W/S or Up/Down

        Vector3 move = new Vector3(moveX, moveY, 0).normalized * moveSpeed * Time.deltaTime;
        transform.position += move;

        // Removed position clamping so player can move freely

        // Shooting mechanic
        fireCooldown -= Time.deltaTime;
        if ((Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)) && fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = fireRate;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null) return;
        Vector3 spawnPos = bulletSpawnPoint ? bulletSpawnPoint.position : transform.position;
        Quaternion spawnRot = transform.rotation;
        GameObject b = Instantiate(bulletPrefab, spawnPos, spawnRot);
        // If PlayerBullet layer exists, assign it to the spawned bullet
        int playerBulletLayer = LayerMask.NameToLayer("PlayerBullet");
        if (playerBulletLayer != -1)
        {
            b.layer = playerBulletLayer;
        }
    }
}
