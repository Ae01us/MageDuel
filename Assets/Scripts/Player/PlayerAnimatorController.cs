using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    private Animator animator;
    private CharacterController controller;
    private PlayerMovement movement;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        controller = GetComponent<CharacterController>();
        movement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (animator == null || controller == null || movement == null) return;

        animator.SetFloat("Speed", movement.AnimationSpeed);
        animator.SetBool("IsJumping", !controller.isGrounded);
    }

    public void PlayAttack1()
    {
        if (animator != null)
            animator.SetTrigger("Attack1");
    }

    public void PlayAttack2()
    {
        if (animator != null)
            animator.SetTrigger("Attack2");
    }
}