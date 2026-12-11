using UnityEngine;
using Unity.Cinemachine;
public class HitEffects : MonoBehaviour
{
    public float shakeStrength = 1f;
    public float shakeFromFreeze = 2f;   // extra strength per second of freeze

    Animator baseBallAnimator;
    CinemachineImpulseSource impulseSource;
    void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
        
    }
    // Camera Shake
    public void CSPlayHit(Vector2 hitDirection, float freezeDuration)
    {
        float strength = shakeStrength + freezeDuration * shakeFromFreeze;

        // shake along the direction of the hit
        Vector3 velocity = hitDirection * strength;
        impulseSource.GenerateImpulseWithVelocity(velocity);

           
    }
    
}
