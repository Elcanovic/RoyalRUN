using UnityEngine;

public class Coin : Pickup
{
    [SerializeField] int scoreAmount = 100;
    ScoreManager scoreManager;

    public void Init(ScoreManager scoreManager)
    {
        this.scoreManager = scoreManager;
    }

    protected override void OnPickup()
    {
        Debug.Log(">>> OnPickup() called! Increasing score by " + scoreAmount);
        
        if (scoreManager != null)
        {
            scoreManager.IncreaseScore(scoreAmount);
        }
        else
        {
            Debug.LogError("ScoreManager was NULL when OnPickup was called!");
        }
    }
}