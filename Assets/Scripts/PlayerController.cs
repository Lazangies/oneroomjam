using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction jumpAction;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private GameObject walkSprite;
    [SerializeField] private GameObject flySprite;
    
    private bool isGrounded = true;
    private bool jumped = false;
    
    public float jumpForce = 5f;
    public float moveForce = 5f;
    public float maxSpeed = 5f;
    public float groundedMaxSpeed = 5f;
    public float airMaxSpeed = 5f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        groundCheck = FindAnyObjectByType<GroundCheck>();
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        rb.AddForce(moveValue * moveForce);
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);

        if (isGrounded)
        {
            maxSpeed = groundedMaxSpeed;
            flySprite.SetActive(false);
            walkSprite.SetActive(true);
        }
        else
        {
            maxSpeed = airMaxSpeed;
            walkSprite.SetActive(false);
            flySprite.SetActive(true);
        }
        
        if(jumpAction.IsPressed() & isGrounded & !jumped)
        {
            Debug.Log("jump");
            jumped = true;
            groundCheck.jumped = true;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
        GroundCheck();

        if (moveValue.x > 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (moveValue.x < 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        
    }

    void GroundCheck()
    {
        isGrounded = groundCheck.isGrounded;
        jumped = groundCheck.jumped;
    }
}
