using UnityEngine;

public class BallMovement : MonoBehaviour
{
    bool roundStarted;
    bool isHit;
    bool whoLastHit;
    Rigidbody2D rb;
    Freeze freeze;
    [SerializeField] public Vector2 ballDirection;
    [SerializeField] public float ballSpeed;
    [SerializeField] float baseBallSpeed, maxBallSpeed;
    [SerializeField] BallController ballController;

    public void Reset()
    {
        isHit = false;
        roundStarted = false;
        ballDirection = new Vector2(0f, -1f);
        baseBallSpeed = 2;
        maxBallSpeed = 90;
        ballSpeed = baseBallSpeed;
        ballController.Reset();
    }
      

    private void Awake()
    {
        isHit = false;
        roundStarted = false;
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballDirection = new Vector2(0f, -1f);
        baseBallSpeed = 2;
        maxBallSpeed = 90;
        ballSpeed = baseBallSpeed;
        freeze = GetComponent<Freeze>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = ballDirection * ballSpeed;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Wall"))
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
            //ballDirection = Vector2.Normalize(transform.position - collision.gameObject.transform.position);
            ballSpeed += 3;
            ballSpeed = Mathf.Clamp(ballSpeed, baseBallSpeed, maxBallSpeed);
        }
    }


    public void SetWhoLastHit(bool who)
    {
        whoLastHit = who;   
    }

}
