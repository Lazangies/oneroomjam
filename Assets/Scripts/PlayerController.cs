using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private InputAction moveAction;
    //private InputAction jumpAction;
    private InputAction shootAction;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private GameObject walkSprite;
    [SerializeField] private GameObject flySprite;

    public Vector2 moveValue;
    
    private bool isGrounded = true;
    //private bool jumped = false;

    public Transform shootPoint;
    [SerializeField] GameObject bulletPrefab;
    
    public float jumpForce = 5f;
    public float moveForce = 20f;
    public float maxSpeed = 20f;
    public float groundedMaxSpeed = 5f;
    public float airMaxSpeed = 20f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        groundCheck = FindAnyObjectByType<GroundCheck>();
        moveAction = InputSystem.actions.FindAction("Move");
        //jumpAction = InputSystem.actions.FindAction("Jump");
        shootAction = InputSystem.actions.FindAction("Attack");
    }

    // Update is called once per frame
    void Update()
    {
        SpriteSwapper();
        PlayerShoot();
    }

    void FixedUpdate()
    {
        MovePlayer();
        GroundCheck();
    }

    void MovePlayer()
    {
        moveValue = moveAction.ReadValue<Vector2>();
        rb.AddForce(moveValue * moveForce);
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
        
        // if(jumpAction.IsPressed() & isGrounded & !jumped)
        // {
        //     Debug.Log("jump");
        //     jumped = true;
        //     groundCheck.jumped = true;
        //     rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        // }
        
        
    }

    void GroundCheck()
    {
        isGrounded = groundCheck.isGrounded;
        //jumped = groundCheck.jumped;
    }

    void SpriteSwapper()
    {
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
    }

    void PlayerShoot()
    {
        if (shootAction.WasPressedThisFrame())
        {
            Debug.Log("shoot shot");

            Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
        }
        
    }
}
