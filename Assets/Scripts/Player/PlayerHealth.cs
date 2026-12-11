using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int startingStocks = 3;
    [SerializeField] private int hitsPerStock = 3;




    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] BoxCollider2D boxCollider2DForPlayer;
    [SerializeField] GameObject AttackHitBox;
    [SerializeField] GameObject PlayerHitBox;
    [SerializeField] Rigidbody2D rigidBody2D;
    [SerializeField] PlayerVFX playerVFX;
    [SerializeField] NewAudioManager audioManager;

    private int currentStocks;
    private int hitsTaken;

    private bool isEliminated;

    public int CurrentStocks => currentStocks;
    public int HitsTaken => hitsTaken;
    public bool IsEliminated => isEliminated;


    public event Action<PlayerHealth> OnHit;
    public event Action<PlayerHealth> OnEliminated;
    public event Action<PlayerHealth> OnLostStock;

    private void Awake()
    {
        currentStocks = startingStocks;
        hitsTaken = 0;
    }

    public void TakeHit()
    {
        if (isEliminated) return;

        hitsTaken++;
        audioManager.PlayImpactSound();
        //Debug.Log($"Player took a hit: {hitsTaken}/{hitsPerStock}");
        if (hitsTaken >= hitsPerStock)
        {
            LoseStock();
            return;
        }
        OnHit?.Invoke(this);
    }

    private void LoseStock()
    {
        currentStocks--;
        hitsTaken = 0;
        OnLostStock?.Invoke(this);

        if (currentStocks <= 0)
        {
            isEliminated = true;

            OnEliminated?.Invoke(this);
        }
    }

    public void Deactivate()
    {
        playerVFX.PlayDeathFX();
        rigidBody2D.bodyType = RigidbodyType2D.Kinematic;
        spriteRenderer.enabled = false;
        boxCollider2DForPlayer.enabled = false;
        GetComponent<PlayerController>().enabled = false;
        AttackHitBox.SetActive(false);
        PlayerHitBox.SetActive(false);
    }

    public void Activate()
    {
        rigidBody2D.bodyType = RigidbodyType2D.Dynamic;
        spriteRenderer.enabled = true;
        boxCollider2DForPlayer.enabled = true;
        PlayerHitBox.SetActive(true);
        GetComponent<PlayerController>().enabled = true;

    }

    public void SetHitBoxOn(bool state)
    {
        PlayerHitBox.SetActive(state);
    }
}
