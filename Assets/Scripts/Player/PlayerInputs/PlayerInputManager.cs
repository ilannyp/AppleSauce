using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private InGameSceneManager inGameSceneManager;


    private bool wasdJoined = false;
    private bool arrowsJoined = false;
    //private bool gamepadJoined = false;

    private void Update()
    {
        if(Keyboard.current == null) return;

        if (!wasdJoined && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            var player = PlayerInput.Instantiate(playerPrefab, controlScheme: "WASD", pairWithDevice: Keyboard.current);
            player.GetComponent<PlayerIdentity>().Initialize(1);
            player.gameObject.name = "Player 1";

            inGameSceneManager.RegisterPlayer(player.GetComponent<PlayerHealth>(), 1);


            if (spawnPoints.Length > 0)
            {
                player.transform.position = spawnPoints[0].position;
            }

            wasdJoined = true;
        }

        if (!arrowsJoined && Keyboard.current.rightCtrlKey.wasPressedThisFrame)
        {
            var player = PlayerInput.Instantiate(playerPrefab, controlScheme: "Arrows", pairWithDevice: Keyboard.current);
            player.GetComponent<PlayerIdentity>().Initialize(2);
            player.gameObject.name = "Player 2";

            inGameSceneManager.RegisterPlayer(player.GetComponent<PlayerHealth>(), 2);

            if (spawnPoints.Length > 1)
            {
                player.transform.position = spawnPoints[1].position;
            }

            arrowsJoined = true;
        }


        //We lazz to do gamepad support
        //foreach (var gamepad in Gamepad.all)
        //{
        //    if (gamepad.buttonSouth.wasPressedThisFrame && !gamepadJoined)
        //    {
        //        PlayerInput.Instantiate(playerPrefab, controlScheme:"Gamepad", pairWithDevice:  gamepad);

        //        gamepadJoined = true;
        //    }
        //}
    }

}
