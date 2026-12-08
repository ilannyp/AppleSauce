using UnityEngine;

public class BallMovement : MonoBehaviour
{
    bool roundStarted;
    bool isHit;
    Rigidbody2D rb;
    [SerializeField] Vector3 ballDirection;
    [SerializeField] float ballSpeed;
    [SerializeField] float baseBallSpeed, maxBallSpeed;

    private void Awake()
    {
        isHit = false;
        roundStarted = false;
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballDirection = new Vector3(0f, -1f, 0f);
        baseBallSpeed = 2;
        maxBallSpeed = 100;
        ballSpeed = baseBallSpeed;
    }

    void FixedUpdate()
    {
        ballDirection.z = ballDirection.y;
        rb.linearVelocity = ballDirection.normalized * ballSpeed;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
         if(collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Wall"))
        {
            // Average the contact normals (handles corner hits more gracefully)
            Vector2 normal = Vector2.zero;
            foreach (ContactPoint2D contact in collision.contacts)
                normal += contact.normal;
            normal.Normalize();

            // If the wall's surface faces mostly left/right -> vertical wall -> flip X
            if (Mathf.Abs(normal.x) > Mathf.Abs(normal.y))
                ballDirection.x = -ballDirection.x;
            else
                ballDirection.y = -ballDirection.y;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("PlayerAttack"))
        {
            ballDirection = Vector3.Normalize(transform.position - collision.gameObject.transform.position);
            ballSpeed += 6;
            ballSpeed = Mathf.Clamp(ballSpeed, baseBallSpeed, maxBallSpeed);
        }
    }
}
