using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthStockUI : MonoBehaviour
{
    [SerializeField] Image firstStock;
    [SerializeField] Image secondStock;
    [SerializeField] Image thirdStock;

    private void Awake()
    {
        Reset();
    }

    [ContextMenu("Reset")]
    public void Reset()
    {
        firstStock.enabled = true;
        secondStock.enabled = true;
        thirdStock.enabled = true;
    }

    [ContextMenu("First Stock Gone")]
    public void FirstStockGone()
    {
        firstStock.enabled = false;
    }
    [ContextMenu("Second Stock Gone")]
    public void SecondStockGone()
    {
        secondStock.enabled = false;
    }
    [ContextMenu("Third Stock Gone")]
    public void ThirdStockGone()
    {
        thirdStock.enabled = false;
    }

    public void RegisterPlayer(PlayerHealth player)
    {
        player.OnEliminated += HandlePlayerEliminated;
        player.OnHit += HandlePlayerOnHit;
        player.OnLostStock += HandlePlayerLostStock;
    }

    private void HandlePlayerLostStock(PlayerHealth health)
    {
        if (health.CurrentStocks == 3)
        {
            FirstStockGone();
        }
        else if (health.CurrentStocks == 2)
        {
            SecondStockGone();
        }
        else if (health.CurrentStocks == 1)
        {
            ThirdStockGone();
        }
    }

    private void HandlePlayerOnHit(PlayerHealth health)
    {
        //no hit counter ui yet
    }

    private void HandlePlayerEliminated(PlayerHealth health)
    {
    }
}
