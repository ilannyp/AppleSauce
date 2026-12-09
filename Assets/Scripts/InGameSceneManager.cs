using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameSceneManager : MonoBehaviour
{
    [SerializeField] GameObject ballPrefab;
    [SerializeField] Transform ballSpawnLocation;

    [SerializeField] Transform player1SpawnLocation;
    [SerializeField] Transform player2SpawnLocation;

    [SerializeField] int ballRespawnTimer = 1;
    [SerializeField] float playerRespawnTimer = 2f;

    private GameObject spawnedBall;
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Main Game Scene Loaded: " + scene.name);

        GameStateManager.Instance.MatchStart();

        SpawnBall();


    }

    public void ResetGameState()
    {
        //reset ball location

        //reset player location


    }

    public void RegisterPlayer(PlayerHealth player)
    {
        player.OnEliminated += HandlePlayerEliminated;
        player.OnHit += HandlePlayerOnHit;
        player.OnLostStock += HandlePlayerLostStock;
    }



    private void HandlePlayerOnHit(PlayerHealth onHitPlayer)
    {
        Debug.Log("Player got hit!");
        DeactivateBall();
        Invoke(nameof(RespawnBall), ballRespawnTimer);
    }

    private void HandlePlayerLostStock(PlayerHealth onPlayerThatLostStock)
    {

        Debug.Log("Player lost 1 stock");
        DeactivateBall();
        DeactivatePlayer(onPlayerThatLostStock);
        Invoke(nameof(RespawnBall), ballRespawnTimer);
        StartCoroutine(WaitAndRespawnPlayer(onPlayerThatLostStock, playerRespawnTimer));

    }

    IEnumerator WaitAndRespawnPlayer(PlayerHealth onPlayerThatLostStock, float playerRespawnTimer)
    {
        yield return new WaitForSeconds(playerRespawnTimer);
        RespawnPlayer(onPlayerThatLostStock);
    }

    private void HandlePlayerEliminated(PlayerHealth eliminatedPlayer)
    {
        Debug.Log("Player eliminated!");

        if (eliminatedPlayer.GetComponent<PlayerIdentity>().PlayerNumber == 2)
        {
            //player 1 won
            GameStateManager.Instance.MatchEnd(GameStateManager.MatchStatus.Player1Win);
        }
        else
        {
            //player 2 won
            GameStateManager.Instance.MatchEnd(GameStateManager.MatchStatus.Player2Win);

        }
        //determine winner
        //update game state
        //show win screen

    }

    private void SpawnBall()
    {
        spawnedBall = Instantiate(
            ballPrefab,
            ballSpawnLocation.position,
            ballSpawnLocation.rotation);
    }

    private void RespawnBall()
    {
        if (spawnedBall == null)
        {
            SpawnBall();
            return;
        }

        spawnedBall.transform.position = ballSpawnLocation.position;
        spawnedBall.GetComponent<BallMovement>().Reset();
        spawnedBall.SetActive(true);
    }

    private void DeactivateBall()
    {
        spawnedBall.SetActive(false);
    }

    private void DeactivatePlayer(PlayerHealth player)
    {
        player.Deactivate();
    }

    private void RespawnPlayer(PlayerHealth player)
    {
        player.Activate();
        

        if (player.GetComponent<PlayerIdentity>().PlayerNumber == 1)
        {
            player.transform.position = player1SpawnLocation.position;
        }
        else
        {
            player.transform.position = player2SpawnLocation.position;
        }
    }




}
