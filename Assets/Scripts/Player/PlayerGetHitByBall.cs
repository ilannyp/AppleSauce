using UnityEngine;

public class PlayerGetHitByBall : MonoBehaviour
{
    [SerializeField] private PlayerIdentity owner;
    [SerializeField] private PlayerHealth playerHealth;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball"))
            return;

        BallController ball = other.GetComponent<BallController>();

        if (ball == null) return;


        PlayerIdentity lastHitter = ball.GetLastHitterPlayerIdentity();


        if (lastHitter == null) return;

        if (lastHitter == owner)
        {
            //Debug.Log("Last hit same player");
            return;
        }

        //Debug.Log($"Player {lastHitter.PlayerNumber} Damages Player {owner.PlayerNumber}");

        playerHealth.TakeHit();



    }
}
