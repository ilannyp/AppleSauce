using System.Collections;
using UnityEngine;

public class Freeze : MonoBehaviour
{
    public Animator animator;
    public bool pauseAnimation;

    Rigidbody2D rb;
    int activeFreezes = 0;

    Vector2 savedVelocity;
    float savedAngularVelocity;
    float savedGravity; 

    public bool isFrozen;
    
    float maxFreezeDuration = 6f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isFrozen = false;
        pauseAnimation = false;
        rb = GetComponent<Rigidbody2D>();
    }
    public void FreezeObjects(float duration)
    {
        duration = Mathf.Clamp(duration, 0f, maxFreezeDuration);
        StartCoroutine(FreezeCoroutine(duration));
    }
    IEnumerator FreezeCoroutine(float duration)
    {

        activeFreezes += 1;
        if (activeFreezes == 1)
        {
            StartFreeze();
            
        }
        yield return new WaitForSecondsRealtime(duration);

        activeFreezes -= 1;
        // in the case someone hits the ball while its alr frozen
        // make sure it stays frozen until the last freeze is over
        if (activeFreezes == 0)
        {
            StopFreeze();
        }
        
        yield return null;
    }

    void StartFreeze()
    {
        isFrozen = true;
        if (pauseAnimation)
        {
            animator.speed = 0f;
        }

        savedVelocity = rb.linearVelocity;
        savedAngularVelocity = rb.angularVelocity;
        savedGravity = rb.gravityScale;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = 0f;
        rb.simulated = false;

    }
    void StopFreeze()
    {
        isFrozen = false;
        rb.simulated = true;
        rb.gravityScale = savedGravity;
        rb.linearVelocity = savedVelocity;
        rb.angularVelocity = savedAngularVelocity;
        if (pauseAnimation)
        {
            animator.speed = 1f;
        }
    }   
}
