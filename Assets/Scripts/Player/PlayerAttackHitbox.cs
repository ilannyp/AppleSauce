using UnityEngine;

public class PlayerAttackHitbox : MonoBehaviour
{
    PlayerController playerController;
    [SerializeField] PlayerIdentity playerIdentity;
    [SerializeField] NewAudioManager audioManager;
    ShockWaveManager swManager;
    BallMovement ballMovement;
    HitEffects hitEffects;
    BackgroundScript bg;
    public bool ballHit;
    public float freezeDuration = 0;
    Freeze freeze;
    private void Start()
    {
        playerController = GetComponentInParent<PlayerController>();
        ballMovement = FindAnyObjectByType<BallMovement>();
        swManager = FindAnyObjectByType<ShockWaveManager>();
        bg = FindAnyObjectByType<BackgroundScript>();
        freeze = playerController.GetComponent<Freeze>();
        hitEffects = GetComponent<HitEffects>();
        ballHit = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ball") && !ballHit)
        {
            BallController ball = collision.GetComponent<BallController>();
            if (ball == null) return;
            ball.RegisterHit(playerIdentity);
            ballHit = true;
            playerController.SetBallDirection();
            ballMovement.ballDirection = playerController.GetBallDirection();

            SetFreezeDuration();
            // Freeze Player
            freeze.FreezeObjects(freezeDuration);
            // Ball freeze, camera shake and animations
            ballMovement.SetStateNames(playerController.gameObject.GetComponent<Animator>());
            ballMovement.GetComponent<Freeze>().FreezeObjects(freezeDuration);
            hitEffects.CSPlayHit(ballMovement.ballDirection, freezeDuration);
            ballMovement.PlayBallAnimations(ballMovement.ballSpeed);

            // Reset Freeze Duration for camera shake & effects
            freezeDuration = 0;
        }
    }

    void SetFreezeDuration()
    {
        // Temp... Instead of hardcoded values change to based on velocity....
        float currentVel = ballMovement.ballSpeed;
        if(currentVel >= 72)
        {
            freezeDuration = 2.5f;
            audioManager.PlaySoundWithInt(9);
            swManager.CallShockWave();
           
        }
        else if(currentVel > 63)
        {
            freezeDuration = 2.0f;
            audioManager.PlaySoundWithInt(Random.Range(2, 4));
            swManager.CallShockWave();
            
        }
        else if(currentVel > 30)
        {
            freezeDuration = 1.0f;
            audioManager.PlaySoundWithInt(Random.Range(0, 3));
        }
        else if(currentVel > 15)
        {
            freezeDuration = 0.3f;
            audioManager.PlaySoundWithInt(Random.Range(0, 2));
        }
        else audioManager.PlaySoundWithInt(Random.Range(0, 2));

        if(currentVel >= 40)
        {
            bg.SetFireOn();
        }
    }

}
