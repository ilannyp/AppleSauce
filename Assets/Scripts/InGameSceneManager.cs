using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameSceneManager : MonoBehaviour
{
    [SerializeField] GameObject ballPrefab;
    [SerializeField] Transform ballSpawnLocation;
    [SerializeField] Transform player1SpawnLocation;
    [SerializeField] Transform player2SpawnLocation;

    [SerializeField] int ballRespawnTimer = 2;
    [SerializeField] float playerRespawnTimer = 2f;
    private GameObject spawnedBall;
    [SerializeField] private PlayerHealthStockUI player1HealthStockUI;
    [SerializeField] private PlayerHealthStockUI player2HealthStockUI;
    [SerializeField] PressButtonToJoinUI player1PressButtonToJoinUI;
    [SerializeField] PressButtonToJoinUI player2PressButtonToJoinUI;

    [SerializeField] RuntimeAnimatorController knuckleAnim;
    [SerializeField] RuntimeAnimatorController batAnim;

    private PlayerHealth player1Health;
    private PlayerHealth player2Health;

    [SerializeField] ShockWaveManager shockWaveManager;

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
        player1Health = null;
        player2Health = null;
        //Debug.Log("Main Game Scene Loaded: " + scene.name);

        GameStateManager.Instance.MatchStart();

        SpawnBall();
        player1HealthStockUI.Reset();
        player2HealthStockUI.Reset();
        player1PressButtonToJoinUI.ShowText();
        player2PressButtonToJoinUI.ShowText();
        shockWaveManager.SetGameBall(spawnedBall);


    }

    public void RegisterPlayer(PlayerHealth player, int playerNumber)
    {
        player.OnEliminated += HandlePlayerEliminated;
        player.OnHit += HandlePlayerOnHit;
        player.OnLostStock += HandlePlayerLostStock;

        if (playerNumber == 1)
        {
            player1HealthStockUI.RegisterPlayer(player);
            player1PressButtonToJoinUI.HideText();
            player1Health = player;
            // Set the animator
            player.GetComponent<Animator>().runtimeAnimatorController = knuckleAnim;
            
        }
        else
        {
            player2HealthStockUI.RegisterPlayer(player);
            player2PressButtonToJoinUI.HideText();
            player2Health = player;

            // Set the animator
            player.GetComponent<Animator>().runtimeAnimatorController = batAnim;
        }
    }


    private void HandlePlayerOnHit(PlayerHealth onHitPlayer)
    {
        Debug.Log("Player got hit!");
        DeactivateBall();
        Invoke(nameof(RespawnBall), ballRespawnTimer);
    }

    private void HandlePlayerLostStock(PlayerHealth onPlayerThatLostStock)
    {

        //Debug.Log("Player lost 1 stock");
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
        player1Health.SetHitBoxOn(false); 
        player2Health.SetHitBoxOn(false);

    }

    private void SpawnBall()
    {
        spawnedBall = Instantiate(
            ballPrefab,
            ballSpawnLocation.position,
            ballSpawnLocation.rotation);

        spawnedBall.GetComponent<BallPositionToUV>().SetCamera();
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
