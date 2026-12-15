using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public InputAction moveAction;
    //private InputAction jumpAction;
    public InputAction shootAction;
    private SFXPlayer SFXPlayer;
    [SerializeField] private GroundCheck groundCheck;
    [SerializeField] private GameObject walkSprite;
    [SerializeField] private GameObject flySprite;
    [SerializeField]private GameObject spriteHolder;

    public Vector2 moveValue;
    
    private bool isGrounded = true;
    public bool isDead = false;
    //private bool jumped = false;

    public Transform shootPoint;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] private AudioClip deathSound;
    
    public float jumpForce = 5f;
    public float moveForce = 50f;
    public float currentMaxSpeed = 20f;
    public float groundedMaxSpeed = 5f;
    public float airMaxSpeed = 20f;
    
    public GameObject lastCheckpoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        groundCheck = FindAnyObjectByType<GroundCheck>();
        spriteHolder =  transform.GetChild(1).gameObject;
        moveAction = InputSystem.actions.FindAction("Move");
        //jumpAction = InputSystem.actions.FindAction("Jump");
        shootAction = InputSystem.actions.FindAction("Attack");
        SFXPlayer = GetComponent<SFXPlayer>();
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
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, currentMaxSpeed);
        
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
            currentMaxSpeed = groundedMaxSpeed;
            flySprite.SetActive(false);
            walkSprite.SetActive(true);
        }
        else
        {
            currentMaxSpeed = airMaxSpeed;
            walkSprite.SetActive(false);
            flySprite.SetActive(true);
        }
    }

    void PlayerShoot()
    {
        if (shootAction.WasPressedThisFrame())
        {
            Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
        }
        
    }

    public void KillPlayer()
    {
        if (!isDead)
        {
            isDead = true;
            shootAction.Disable();
            moveAction.Disable();
            SFXPlayer.PlaySound(deathSound);
            spriteHolder.transform.localScale = new Vector3(spriteHolder.transform.localScale.x, -1, 1);
            Invoke(nameof(Respawn), 2f);
        }
        
    }
    
    void Respawn()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0;
        transform.position = lastCheckpoint.transform.position;
        spriteHolder.transform.localScale = new Vector3(spriteHolder.transform.localScale.x, 1, 1);
        isDead = false;
        moveAction.Enable();
        shootAction.Enable();
        
    }

    public void NewCheckpoint(GameObject checkpoint)
    {
        lastCheckpoint = checkpoint;
    }
    
    public void FreezePlayer()
    {
        moveAction.Disable();
        shootAction.Disable();
    }

    public void UnFreezePlayer()
    {
        if (!isDead)
        {
            moveAction.Enable();
            shootAction.Enable();
        }
        
    }
}
