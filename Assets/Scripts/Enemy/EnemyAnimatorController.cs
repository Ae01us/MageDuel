using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimatorController : MonoBehaviour
{
    private Animator animator;
    private NavMeshAgent agent;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            Debug.LogError(name + ": No Animator found in children.");
    }

    void Update()
    {
        if (animator == null || agent == null) return;

        animator.SetFloat("Speed", agent.velocity.magnitude);
    }

    public void PlayAttack()
    {
        Debug.Log(name + ": Attack animation trigger called");

        if (animator == null) return;

        animator.ResetTrigger("Attack");
        animator.SetTrigger("Attack");

        // Force play the exact state name from your Animator
        animator.CrossFade("attack", 0.05f, 0);
    }
}