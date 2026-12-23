using UnityEngine;

public class Coin : PickUp
{
    [SerializeField] int scoreAmount = 10;
    protected override void OnPickUp()
    {
        ScoreManager.Instance.Add(scoreAmount);
    }
}
