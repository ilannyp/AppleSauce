using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    [Header("Ground Check Settings")]
    [SerializeField] 
    Transform groundObj;
    [SerializeField] 
    float groundCheckRadius = 0.2f;
    [SerializeField] 
    LayerMask groundLayer;

    [Header("Movement Settings")]

    [SerializeField]
    float velocity;
    float jumpForce = 16f;

    public bool isGrounded;

    // Based on what button is pressed
    Vector2 moveInput;  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    public void onJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            Debug.Log("Jumping");
            // !! ZERO OUT THE Y VELOCITY ELSE KENA JUMP BOOST !!
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundObj.position, groundCheckRadius, groundLayer);

    }
    private void FixedUpdate()
    {
        float verticalVelocity = rb.linearVelocity.y;
        rb.linearVelocity = new Vector2(moveInput.x * velocity, verticalVelocity);
        
    }
}
