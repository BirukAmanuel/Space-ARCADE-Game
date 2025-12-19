using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 2f;

    int playerBulletLayer = -1;
    int enemyBulletLayer = -1;
    int playerLayer = -1;
    int enemyLayer = -1;

    void Start()
    {
        Destroy(gameObject, lifeTime);
        playerBulletLayer = LayerMask.NameToLayer("PlayerBullet");
        enemyBulletLayer = LayerMask.NameToLayer("EnemyBullet");
        playerLayer = LayerMask.NameToLayer("Player");
        enemyLayer = LayerMask.NameToLayer("Enemy");
    }

    void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        int otherLayer = other.gameObject.layer;
        int myLayer = gameObject.layer;

        // If this bullet is a player bullet
        if (myLayer == playerBulletLayer)
        {
            // Hit enemy
            if (otherLayer == enemyLayer || other.CompareTag("Enemy"))
            {
                var h = other.GetComponent<Health>();
                if (h != null) h.TakeDamage(1);
                Destroy(this.gameObject);
                return;
            }

            // Collide with enemy bullet -> cancel each other
            if (otherLayer == enemyBulletLayer)
            {
                Destroy(other.gameObject);
                Destroy(this.gameObject);
                return;
            }
        }

        // If this bullet is an enemy bullet
        if (myLayer == enemyBulletLayer)
        {
            // Hit player
            if (otherLayer == playerLayer || other.CompareTag("Player"))
            {
                var h = other.GetComponent<Health>();
                if (h != null) h.TakeDamage(1);
                Destroy(this.gameObject);
                return;
            }

            // Collide with player bullet -> cancel each other
            if (otherLayer == playerBulletLayer)
            {
                Destroy(other.gameObject);
                Destroy(this.gameObject);
                return;
            }
        }

        // Fallback: if other is tagged Bullet, cancel
        if (other.CompareTag("Bullet") && other.gameObject != this.gameObject)
        {
            Destroy(other.gameObject);
            Destroy(this.gameObject);
        }
    }
}
