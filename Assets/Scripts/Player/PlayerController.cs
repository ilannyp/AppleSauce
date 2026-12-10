using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class PlayerController : MonoBehaviour
{
    private static WaitForSeconds attackLength = new(0.5f);
    private static WaitForSeconds attackCooldown = new(0.5f);
   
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
    BoxCollider2D playerHitbox;
    [SerializeField]
    PlayerAttackHitbox attackHitbox;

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



    Freeze playerFreeze;
    Animator animator;

    // Based on what button is pressed
    Vector2 moveInput;

    Vector2 ballDirection;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        playerFreeze = GetComponent<Freeze>();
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
        // Test Animator
         
        //Debug.Log("Move Input x: " + moveInput.x + ", y: " + moveInput.y);
    }
    void CharacterAnimation()
    {
        if (!isAttacking)
        {
            if (!isGrounded)
            {
                //animator.SetBool("isRunning", false);
                if (rb.linearVelocity.y <= 0)
                {
                    currentState = PlayerState.Falling;
                }
                else
                {
                    currentState = PlayerState.Jumping;
                }
            }
            else if (isGrounded && rb.linearVelocity.x == 0)
            {
                currentState = PlayerState.Idle;
            }
            else if (isGrounded && rb.linearVelocity.x != 0 && moveInput.x != 0)
            {
                currentState = PlayerState.Running;
            }
            else if (isGrounded && rb.linearVelocity.x != 0 && moveInput.x == 0)
            {
                currentState = PlayerState.Sliding;
            }
        }
        else
        {
            currentState = PlayerState.Hitting;
        }


        if (moveInput.x > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
            isFacingRight = true;
        }
        else if (moveInput.x < 0)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
            isFacingRight = false;
        }

    }
    private void FixedUpdate()
    {
        if(playerFreeze.isFrozen)
        {
            // while frozen, hard set the player state to hitting and play the attack animation
            animator.SetInteger("PlayerState", (int)PlayerState.Hitting);
            return;
        }
        animator.SetInteger("PlayerState", (int)currentState);
        float verticalVelocity = rb.linearVelocity.y;
        //animator.SetFloat("velY", verticalVelocity);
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
    public bool GetIsAttacking()
    {
        return isAttacking;
    }
    IEnumerator PlayerAttack()
    {
        canAttack = false;
        isAttacking = true;
        attackHitbox.gameObject.SetActive(true);
        yield return attackLength;
        
        isAttacking = false;
        if(attackHitbox.ballHit)
        {
            attackHitbox.ballHit = false;
        }
        attackHitbox.gameObject.SetActive(false);
        yield return attackCooldown;
        canAttack = true;

    }

    public void OnNewMove(InputValue inputValue)
    {
        if (playerHitbox.enabled == false) return;
        moveInput = inputValue.Get<Vector2>();
    }

    public void OnNewAttack(InputValue inputValue)
    {
        if (playerHitbox.enabled == false) return;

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

    public int whichCharacter()
    {
        if (animator.name == "KnuckleAnimator")
        {
            return 1;
        }
        else
            return 2;
    }
}

