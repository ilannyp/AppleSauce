using UnityEngine;
using Unity.Cinemachine;
public class HitEffects : MonoBehaviour
{
    public float shakeStrength = 1f;
    public float shakeFromFreeze = 2f;   // extra strength per second of freeze

    CinemachineImpulseSource impulseSource;
    void Awake()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }
    public void PlayHit(Vector2 hitDirection, float freezeDuration)
    {
        float strength = shakeStrength + freezeDuration * shakeFromFreeze;

        // shake along the direction of the hit
        Vector3 velocity = hitDirection * strength;
        impulseSource.GenerateImpulseWithVelocity(velocity);
    }
}
