using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;

    [Header("Jump")]
    public float jumpHeight = 1.5f;

    [Header("Gravity")]
    public float gravity = -20f;

    [Header("Facing / Rotation")]
    public Transform cameraTransform;
    public bool alwaysFaceCamera = true;
    public float rotateSpeed = 12f;

    private CharacterController controller;
    private PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction jumpAction;
    private CameraFollow camFollow;

    private Vector3 verticalVelocity;
    private Vector3 _lastMoveDir;

    public float AnimationSpeed { get; private set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        camFollow = Camera.main.GetComponent<CameraFollow>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (playerInput != null && playerInput.actions != null)
        {
            moveAction = playerInput.actions["Move"];
            jumpAction = playerInput.actions["Jump"];
        }
    }

    void OnEnable()
    {
        if (jumpAction != null)
            jumpAction.performed += OnJump;
    }

    void OnDisable()
    {
        if (jumpAction != null)
            jumpAction.performed -= OnJump;
    }

    void Update()
    {
        HandleMovement();
        HandleRotation();
        ApplyGravity();
    }

    void HandleRotation()
    {
        if (!alwaysFaceCamera || _lastMoveDir.sqrMagnitude < 0.001f) return;

        Quaternion targetRot = Quaternion.LookRotation(_lastMoveDir);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            rotateSpeed * Time.deltaTime
        );
    }

    void HandleMovement()
    {
        if (moveAction == null) return;

        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        // Get yaw-only rotation from the camera — strips pitch entirely
        CameraFollow camFollow = Camera.main.GetComponent<CameraFollow>();
        Quaternion yawRotation = Quaternion.Euler(0f, camFollow.Yaw, 0f);

        Vector3 camForward = yawRotation * Vector3.forward;
        Vector3 camRight   = yawRotation * Vector3.right;

        Vector3 moveDir = camForward * moveInput.y + camRight * moveInput.x;

        _lastMoveDir = moveDir;
        AnimationSpeed = moveDir.magnitude;

        if (moveDir.sqrMagnitude < 0.001f) return;

        controller.Move(moveDir.normalized * moveSpeed * Time.deltaTime);
    }

    void OnJump(InputAction.CallbackContext ctx)
    {
        if (controller.isGrounded)
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
}