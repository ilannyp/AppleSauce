using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    enum PlayerState
    {
        Idle,
        Running,
        Jumping,
        Falling,
        Hitting,
        Sliding,
        Dead
    }
    Rigidbody2D rb;
    PlayerState currentState;
    [Header("Ground Check Settings")]
    [SerializeField] 
    Transform groundObj;


    [Header("Movement Settings")]
    [SerializeField]
    float maxSpeed;
    [SerializeField]
    float accVelocity;      // Acceleration velocity
    [SerializeField]
    float decVelocity;     // Deceleration velocity
    [SerializeField]
    float jumpForce = 16f;

    public bool isGrounded;

    Animator animator;

    // Based on what button is pressed
    Vector2 moveInput;  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        currentState = PlayerState.Idle;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

    }
    
    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        { 
           // Debug.Log("Jumping");
            // !! ZERO OUT THE Y VELOCITY ELSE KENA JUMP BOOST !!
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
    // Update is called once per frame
    void Update()
    {
     
    }
    void CharacterAnimation()
    {
        if (!isGrounded)
        {
            if(rb.linearVelocity.y <= 0)
            {
                currentState = PlayerState.Falling;
                animator.SetBool("isFalling", true);
                animator.SetBool("isJumping", false);
            }
            else
            {
                currentState = PlayerState.Jumping;
                animator.SetBool("isJumping", true);
            }
        }
        switch (currentState)
        {

            case PlayerState.Idle:
                if (moveInput.x != 0 && isGrounded)
                {
                    currentState = PlayerState.Running;
                    animator.SetBool("isRunning", true);
                }
                break;
            case PlayerState.Running:
                if (moveInput.x == 0 && isGrounded)
                {
                    currentState = PlayerState.Sliding;
                    animator.SetBool("isRunning", false);
                    animator.SetBool("isSliding", true);
                }
                break;
            case PlayerState.Sliding:

                if (moveInput.x != 0 && isGrounded)
                {
                    currentState = PlayerState.Running;
                    animator.SetBool("isRunning", true);
                    animator.SetBool("isSliding", false);
                }
                else if (isGrounded && rb.linearVelocity.x == 0)
                {
                    currentState = PlayerState.Idle;
                    animator.SetBool("isSliding", false);
                }
                break;
            case PlayerState.Falling:
                if (isGrounded)
                {
                    if (rb.linearVelocityX == 0)
                    {
                        animator.SetBool("isRunning", false);
                        currentState = PlayerState.Idle;
                    }
                    else
                    {
                        animator.SetBool("isRunning", true);
                        currentState = PlayerState.Running;
                    }
                    animator.SetBool("isFalling", false);
                }
                break;
        }
        
        if (moveInput.x > 0)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
        else if (moveInput.x < 0)
        {

            GetComponent<SpriteRenderer>().flipX = true;
        }

    }
    private void FixedUpdate()
    {
        float verticalVelocity = rb.linearVelocity.y;
        float targetHorizontalVelocity = moveInput.x * maxSpeed;
        // rate of change of velocity based on whether the player is accelerating or decelerating
        float rate = Mathf.Abs(targetHorizontalVelocity) > 0.01f ? accVelocity : decVelocity;
        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetHorizontalVelocity, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, verticalVelocity);
        CharacterAnimation();
        // Debug.Log("Velocity: " + rb.linearVelocity);

    }
}
