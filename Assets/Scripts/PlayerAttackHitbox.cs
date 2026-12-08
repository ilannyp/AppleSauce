using UnityEngine;

public class PlayerAttackHitbox : MonoBehaviour
{
    PlayerController playerController;
    BallMovement ballMovement;
    private void Start()
    {
        playerController = GetComponentInParent<PlayerController>();
        ballMovement = FindAnyObjectByType<BallMovement>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            playerController.SetBallDirection();
            ballMovement.ballDirection = playerController.GetBallDirection();  
            
            //Debug.Log("Hit Ball");
        }
    }

}
