using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Input")]
    public PlayerInput playerInput;
    [SerializeField] private InputAction moveAction;
    [SerializeField] private InputAction jumpAction;

    [Header("Animator")]
    public Animator animator;

    [Header("Movement")]
    public float moveSpeed = 8f;
    public float rotateSpeed = 8f;
    public CharacterController controller;
    bool isRunning;

    [Header("Gravity Check")]
    public float gravity;
    public float resetGravity;
    public Vector3 playerVelocity;


    [Header("Jump")]
    public float jumpHeight;
    public Transform groundCheck;
    public LayerMask groundLayer;
    bool isGrounded;

    public float coyoteTime = 0.2f;
    float coyoteTimeCounter;

    [Header("Audio")]
    public AudioClip jumpClip;
    public AudioSource playerSource;

    void Start()
    {
        playerSource = GetComponent<AudioSource>();

        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];

        animator = GetComponentInChildren<Animator>();
    }
 
    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }

    void Update()
    {
        Jump();
        ApplyGravity();

    }

    void FixedUpdate()
    {

        Movement();
    }

    void Movement()
    {

        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector3 moveDirection = new Vector3(moveInput.x, playerVelocity.y, 0f);

        Vector3 moveRotation = new Vector3(moveDirection.x, 0f, 0f);

        animator.SetFloat("Speed", Mathf.Abs(moveDirection.x));
        if (moveRotation != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveRotation), rotateSpeed * Time.deltaTime);
        }

        isRunning = moveRotation != Vector3.zero;

        animator.SetBool("Running", IsRunning());
        controller.Move(moveDirection * moveSpeed * Time.deltaTime);
    }

    bool IsRunning()
    {
        return isRunning;
    }

    void ApplyGravity()
    {
        if (controller.isGrounded)
        {
            playerVelocity.y = resetGravity;
        }
        else
        {
            playerVelocity.y += gravity * Time.deltaTime;
        }
    }

    void Jump()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (isGrounded)
        {
            animator.SetBool("Jumping", false);
        }
        else
        {
            animator.SetBool("Jumping", true);
        }

        if (jumpAction.triggered && coyoteTimeCounter > 0f)
        {
            if (playerSource != null)
            {
                playerSource.pitch = Random.Range(0.9f, 1.1f);
                playerSource.PlayOneShot(jumpClip);
            }

            coyoteTimeCounter = 0f;
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

}
