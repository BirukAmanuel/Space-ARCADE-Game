using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float stopDistance = 3f;
    public Transform player; // Assign this in the Inspector
    [Header("Shooting")]
    public GameObject enemyBulletPrefab;
    public Transform shootPoint; // optional, place in front of enemy so bullet doesn't hit owner
    public float fireRate = 1f;
    private float fireCooldown = 0f;
    private enum State { Spawning, Moving, Dead }
    private State currentState = State.Spawning;

    void Start()
    {
        currentState = State.Moving;
    }

    void Update()
    {
        if (currentState == State.Moving && player != null)
        {
            float dist = Vector3.Distance(transform.position, player.position);
            if (dist > stopDistance)
            {
                // Move toward player
                Vector3 dir = (player.position - transform.position).normalized;
                transform.position += dir * moveSpeed * Time.deltaTime;
            }
            else
            {
                // In stop range: stand still and shoot at player
                fireCooldown -= Time.deltaTime;
                if (fireCooldown <= 0f)
                {
                    ShootAtPlayer();
                    fireCooldown = fireRate;
                }
            }
        }
    }

    void ShootAtPlayer()
    {
        if (enemyBulletPrefab == null || player == null) return;

        Vector3 spawnPos = shootPoint ? shootPoint.position : transform.position + (player.position - transform.position).normalized * 0.6f;
        Vector3 dir = (player.position - spawnPos).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        Quaternion rot = Quaternion.Euler(0f, 0f, angle);

        GameObject bullet = Instantiate(enemyBulletPrefab, spawnPos, rot);

        // Prevent bullet from colliding immediately with the shooter
        Collider2D bulletCol = bullet.GetComponent<Collider2D>();
        Collider2D myCol = GetComponent<Collider2D>();
        if (bulletCol != null && myCol != null)
        {
            Physics2D.IgnoreCollision(bulletCol, myCol);
        }
        // If the PlayerBullet/EnemyBullet layers exist, set this bullet to the EnemyBullet layer
        int enemyBulletLayer = LayerMask.NameToLayer("EnemyBullet");
        if (enemyBulletLayer != -1)
        {
            bullet.layer = enemyBulletLayer;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (currentState != State.Moving) return;

        int otherLayer = other.gameObject.layer;
        int playerBulletLayer = LayerMask.NameToLayer("PlayerBullet");

        // If the project uses the PlayerBullet layer, react to it
        if (playerBulletLayer != -1 && otherLayer == playerBulletLayer)
        {
            Destroy(other.gameObject);
            Die();
            return;
        }

        // Fallback: if the other object has a Health component, treat it as a hit (covers cases where layers aren't set yet)
        var h = other.GetComponent<Health>();
        if (h != null)
        {
            Destroy(other.gameObject);
            Die();
        }
    }

    void Die()
    {
        currentState = State.Dead;
        Destroy(gameObject);
    }
}
