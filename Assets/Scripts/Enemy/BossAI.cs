using UnityEngine;
using UnityEngine.AI;

public class BossAI : MonoBehaviour
{
    public Transform target;
    public NavMeshAgent agent;

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float stoppingDistance = 8f;

    [Header("Attack")]
    public GameObject bossProjectilePrefab;
    public Transform firePoint;
    public float attackCooldown = 10f;

    private float nextAttackTime;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.stoppingDistance = stoppingDistance;
        }
    }

    void Update()
    {
        if (target == null) return;

        if (agent != null && agent.isOnNavMesh)
        {
            agent.SetDestination(target.position);
        }

        transform.LookAt(new Vector3(target.position.x, transform.position.y, target.position.z));

        if (Time.time >= nextAttackTime)
        {
            ShootProjectile();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void ShootProjectile()
    {
        if (bossProjectilePrefab == null || firePoint == null || target == null) return;

        Vector3 aimPoint = target.position + Vector3.up * 1f; 
        Vector3 direction = (aimPoint - firePoint.position).normalized;

        GameObject proj = Instantiate(
            bossProjectilePrefab,
            firePoint.position,
            Quaternion.LookRotation(direction)
        );

        BossProjectile bossProjectile = proj.GetComponent<BossProjectile>();

        if (bossProjectile != null)
        {
            bossProjectile.Launch(direction);
        }
    }
}