using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 18f;
    public float lifetime = 3f;
    public int damage = 25;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector3 direction)
    {
        var rb = GetComponent<Rigidbody>();
        rb.linearVelocity = direction.normalized * speed;
    }

    void OnCollisionEnter(Collision collision)
    {
        var enemyHealth = collision.collider.GetComponentInParent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }
    }
}