using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform target;

    [Header("Detection")]
    public float detectRange = 5000f;
    public float attackRange = 2f;

    [Header("Attack")]
    public float attackCooldown = 1f;
    public int attackDamage = 10;
    public float attackDamageDelay = 0.35f;

    private NavMeshAgent agent;
    private EnemyAnimatorController enemyAnimator;

    private float nextAttackTime;
    private float pathUpdateTimer;
    private const float PATH_UPDATE_INTERVAL = 0.2f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyAnimator = GetComponent<EnemyAnimatorController>();

        if (enemyAnimator == null)
            Debug.LogWarning($"{name}: EnemyAnimatorController missing.");
    }

    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                target = player.transform;
                Debug.Log($"{name}: Found player via tag.");
            }
            else
            {
                Debug.LogError($"{name}: Could not find player! Make sure it is tagged Player.");
            }
        }

        if (agent != null)
        {
            agent.stoppingDistance = Mathf.Max(agent.stoppingDistance, attackRange * 0.9f);
            agent.updateRotation = false;
        }
    }

    void Update()
    {
        if (target == null) return;
        if (agent == null || !agent.enabled || !agent.isOnNavMesh) return;

        float distSqr = (target.position - transform.position).sqrMagnitude;
        float detectSqr = detectRange * detectRange;
        float attackSqr = attackRange * attackRange;

        if (distSqr > detectSqr)
        {
            StopAgent();
            return;
        }

        if (distSqr <= attackSqr)
        {
            StopAgent();
            FaceTarget();
            TryAttack();
            return;
        }

        ChaseTarget();
    }

    void ChaseTarget()
    {
        agent.isStopped = false;

        pathUpdateTimer -= Time.deltaTime;

        if (pathUpdateTimer <= 0f)
        {
            pathUpdateTimer = PATH_UPDATE_INTERVAL;
            agent.SetDestination(target.position);
        }

        FaceMovementDirection();
    }

    void StopAgent()
    {
        if (agent == null) return;

        if (!agent.isStopped)
            agent.isStopped = true;

        agent.ResetPath();
    }

    void FaceTarget()
    {
        if (target == null) return;

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(dir.normalized);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            180f * Time.deltaTime
        );
    }

    void FaceMovementDirection()
    {
        Vector3 velocity = agent.velocity;
        velocity.y = 0f;

        if (velocity.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(velocity.normalized);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            360f * Time.deltaTime
        );
    }

    void TryAttack()
    {
        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;

        if (enemyAnimator != null)
        {
            enemyAnimator.PlayAttack();
        }

        Invoke(nameof(ApplyAttackDamage), attackDamageDelay);
    }

    void ApplyAttackDamage()
    {
        if (target == null) return;

        float distSqr = (target.position - transform.position).sqrMagnitude;
        float attackSqr = attackRange * attackRange;

        if (distSqr > attackSqr) return;

        Health health =
            target.GetComponent<Health>() ??
            target.GetComponentInParent<Health>() ??
            target.GetComponentInChildren<Health>();

        if (health != null)
        {
            health.TakeDamage(attackDamage);
            Debug.Log($"{name} hits {target.name} for {attackDamage}");
        }
        else
        {
            Debug.LogWarning($"{name}: No Health component found on target.");
        }
    }
}