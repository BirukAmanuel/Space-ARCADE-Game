using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 1;
    private int hp;

    void Awake()
    {
        hp = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
