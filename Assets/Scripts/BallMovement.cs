using UnityEngine;

public class BallMovement : MonoBehaviour
{
    bool roundStarted;
    bool isHit;
    Rigidbody2D rb;

    private void Awake()
    {
        isHit = false;
        roundStarted = false;
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void FixedUpdate()
    {
        rb.linearVelocity = rb.linearVelocity.normalized * 25;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Wall"))
        {
           
        }
    }
    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0.5f, 0f, 0f) * Time.deltaTime;
    }
}
