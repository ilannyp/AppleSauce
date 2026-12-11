using Unity.VisualScripting;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] public Vector2 ballDirection;
    [SerializeField] public float ballSpeed;
    [SerializeField] float baseBallSpeed, maxBallSpeed;
    [SerializeField] BallController ballController;
    [SerializeField] Animator baseBallAnimator;
    [SerializeField] Animator secondaryBallAnimator;
    BackgroundScript bgController;
    string charString = "";

    public void Reset()
    {
        ballDirection = new Vector2(0f, -1f);
        baseBallSpeed = 2;
        maxBallSpeed = 90;
        ballSpeed = baseBallSpeed;
        ballController.Reset();
        bgController.ChangeTwist(15.1f);
        bgController.ChangeSpinSpeed(1f);
    }

    private void OnDisable()
    {

    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballDirection = new Vector2(0f, -1f);
        baseBallSpeed = 2;
        maxBallSpeed = 90;
        ballSpeed = baseBallSpeed;
        bgController = FindAnyObjectByType<BackgroundScript>();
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
            ballSpeed += 3;
            ballSpeed = Mathf.Clamp(ballSpeed, baseBallSpeed, maxBallSpeed);
        }
    }

    public void PlayBallAnimations(float bs)
    {

        if(bs < maxBallSpeed*0.2f)
        {
            baseBallAnimator.Play("BallHit1", 0, 0.0f);
            secondaryBallAnimator.Play(charString+"1", 0, 0.0f);
            bgController.ChangeSpinSpeed(3.5f);
            bgController.ChangeTwist(25.1f);
        }
        else if(bs < maxBallSpeed * 0.6f)
        {
            baseBallAnimator.Play("BallHit1", 0, 0.0f);
            secondaryBallAnimator.Play(charString+"2", 0, 0.0f);
            bgController.ChangeSpinSpeed(9.5f);
            bgController.ChangeTwist(55.1f);
        }
        else 
        {
            baseBallAnimator.Play("BallHit2", 0, 0.0f);
            secondaryBallAnimator.Play(charString + "3", 0, 0.0f);
            bgController.ChangeSpinSpeed(15.5f);
            bgController.ChangeTwist(180.1f);
        }
    }

    // called in PlayerAttackHitbox to set
    public string SetStateNames(Animator a)
    {
        if (a.runtimeAnimatorController.name == "KnuckleAnimator")
        {
            charString = "BlueHitBall";
        }
        else
            charString = "RedHitBall";
        return charString;
    }
}
