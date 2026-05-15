using System.Collections.Generic;
using UnityEngine;

public class InfernoWave : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 1f;
    public int damage = 40;

    public float expandSpeed = 4f;
    public float maxWidth = 8f;

    private Vector3 moveDirection;
    private bool hasLaunched = false;

    private HashSet<EnemyHealth> damagedEnemies = new HashSet<EnemyHealth>();

    public void Launch(Vector3 direction)
    {
        moveDirection = direction.normalized;
        hasLaunched = true;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (!hasLaunched) return;

        transform.position += moveDirection * speed * Time.deltaTime;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Min(scale.x + expandSpeed * Time.deltaTime, maxWidth);
        transform.localScale = scale;
    }

    void OnTriggerEnter(Collider other)
    {
        TryDamageEnemy(other);
    }

    void OnTriggerStay(Collider other)
    {
        TryDamageEnemy(other);
    }

    void TryDamageEnemy(Collider other)
    {
        EnemyHealth enemy =
            other.GetComponent<EnemyHealth>() ??
            other.GetComponentInParent<EnemyHealth>() ??
            other.GetComponentInChildren<EnemyHealth>();

        if (enemy == null) return;

        if (damagedEnemies.Contains(enemy)) return;

        damagedEnemies.Add(enemy);
        enemy.TakeDamage(damage);

        Debug.Log("Inferno Wave damaged: " + enemy.name);
    }
}