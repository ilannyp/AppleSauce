using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class PlayerController : MonoBehaviour
{
    private static WaitForSeconds attackLength = new(0.3f);
    private static WaitForSeconds attackCooldown = new(0.5f);
    enum BallDirection
    {
        Up,
        Down,
        Left,
        Right
    }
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
    [SerializeField] PlayerState currentState;
    [Header("Component Settings")]
    [SerializeField] 
    Transform groundObj;
    [SerializeField]
    BoxCollider2D playerHitbox;
    [SerializeField]
    BoxCollider2D attackHitbox;

    [Header("Movement Settings")]
    [SerializeField]
    float maxSpeed;
    [SerializeField]
    float accVelocity;      // Acceleration velocity
    [SerializeField]
    float decVelocity;     // Deceleration velocity
    [SerializeField]
    float jumpForce = 16f;

    [Header("Boolean Checks")]
    public bool isGrounded;
    bool canAttack;
    bool isAttacking;
    bool isFacingRight;
    Animator animator;

    // Based on what button is pressed
    Vector2 moveInput;

    Vector2 ballDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        currentState = PlayerState.Idle;
        canAttack = true;
        isAttacking = false;
        isFacingRight = true;
    }

    public void OnMove(InputValue value)
    {
        Debug.Log("OnMove");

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
    public void OnAttack(InputValue value)
    {
        Debug.Log("OnAttack");
        if (value.isPressed && canAttack)
        {
            StartCoroutine(PlayerAttack());
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {

            //Debug.Log("Hit Ball");
        }
    }
    private void OnCollisionStay2D(Collision2D collision)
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
       
       // Debug.Log("Current State: " + currentState);
    }
    void CharacterAnimation()
    {
        if (!isGrounded)
        {
            animator.SetBool("isRunning", false);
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
            case PlayerState.Hitting:
               
                break;
        }
        
        if (moveInput.x > 0)
        {
            //GetComponent<SpriteRenderer>().flipX = false;
            transform.rotation = Quaternion.Euler(0, 0, 0);
            isFacingRight = true;
        }
        else if (moveInput.x < 0)
        {
            //GetComponent<SpriteRenderer>().flipX = true;
            transform.rotation = Quaternion.Euler(0, 180, 0);
            isFacingRight = false;
        }

    }
    private void FixedUpdate()
    {
        float verticalVelocity = rb.linearVelocity.y;
        animator.SetFloat("velY", verticalVelocity);
        float targetHorizontalVelocity = moveInput.x * maxSpeed;
        // rate of change of velocity based on whether the player is accelerating or decelerating
        float rate = Mathf.Abs(targetHorizontalVelocity) > 0.01f ? accVelocity : decVelocity;
        float newX = Mathf.MoveTowards(rb.linearVelocity.x, targetHorizontalVelocity, rate * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newX, verticalVelocity);
        CharacterAnimation();
        // Debug.Log("Velocity: " + rb.linearVelocity);

    }
    public void SetBallDirection()
    {
        ballDirection = new Vector2(0f, 0f);
        if(isFacingRight)
        {
            ballDirection.x = 1f;
        }
        else
        {
            ballDirection.x = -1f;
        }
        if(moveInput.y > 0)
        {
            ballDirection.y = 1f;
        }
        else if (moveInput.y < 0)
        {
            ballDirection.y = -1f;
        }
        else
        {
            ballDirection.y = 0f;
        }
    }
    public Vector2 GetBallDirection()
    {
        return ballDirection;
    }
    IEnumerator PlayerAttack()
    {
        currentState = PlayerState.Hitting;
        canAttack = false;
        isAttacking = true;
        attackHitbox.gameObject.SetActive(true);
        animator.Play("KnuckleAttack");
        yield return attackLength;
        animator.Play("KnuckleIdle");
        attackHitbox.gameObject.SetActive(false);
        currentState = PlayerState.Idle;
        isAttacking = false;
        yield return attackCooldown;
        canAttack = true;

    }

    public void OnNewMove(InputValue inputValue)
    {
        Debug.Log("OnNewMove");
        moveInput = inputValue.Get<Vector2>();
    }

    public void OnNewAttack(InputValue inputValue)
    {
        Debug.Log("OnNewAttack");
        if (inputValue.isPressed && canAttack)
        {
            StartCoroutine(PlayerAttack());
        }
    }

    public void OnNewJump(InputValue inputValue)
    {
        if (inputValue.isPressed && isGrounded)
        {
            // Debug.Log("Jumping");
            // !! ZERO OUT THE Y VELOCITY ELSE KENA JUMP BOOST !!
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

}

