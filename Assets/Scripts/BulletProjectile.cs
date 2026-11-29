using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 24f;
    [SerializeField] private float lifeTime = 2.5f;
    [SerializeField] private int damage = 25;

    private bool hasHit;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        // Ignore the player and other bullets
        if (other.CompareTag("Player") || other.GetComponent<BulletProjectile>() != null)
        {
            return;
        }

        // If hitting an enemy with a Health component, deal damage and destroy the bullet
        if (other.CompareTag("Enemy") && other.TryGetComponent<Health>(out Health enemyHealth))
        {
            hasHit = true;
            enemyHealth.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}