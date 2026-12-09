using UnityEngine;

public class PlayerAttackHitbox : MonoBehaviour
{
    PlayerController playerController;
    BallMovement ballMovement;
    public bool ballHit;
    Freeze freeze;
    private void Start()
    {
        playerController = GetComponentInParent<PlayerController>();
        ballMovement = FindAnyObjectByType<BallMovement>();
        freeze = GetComponentInParent<Freeze>();
        ballHit = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ball") && !ballHit)
        {
            ballHit = true;
            playerController.SetBallDirection();
            ballMovement.ballDirection = playerController.GetBallDirection();  
            freeze.FreezeObjects(1f);
            Debug.Log("Hitbox Triggered");
        }
    }

}
