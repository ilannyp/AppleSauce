using UnityEngine;

public class BallController : MonoBehaviour
{
    private PlayerIdentity lastHitter;
    public void Reset()
    {
        lastHitter = null;
    }


    public void RegisterHit(PlayerIdentity player)
    {
        if (player == null) return;

        lastHitter = player;

        //Debug.Log($"Last hitter: Player {player.PlayerNumber}");

    }

    public PlayerIdentity GetLastHitterPlayerIdentity()
    {
        if (lastHitter == null)
        {
            //Debug.Log("Ball Got reseted");
            return null;
        }

        return lastHitter;
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    PlayerIdentity player = collision.collider.GetComponent<PlayerIdentity>();

    //    if (player == null)
    //        return;

    //    if (player == lastHitter) return;

    //    Debug.Log($"Player {player.PlayerNumber} takes damage!");

    //    //TODO: DO DMG HERE
    //}


}
