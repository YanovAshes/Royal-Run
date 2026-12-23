using UnityEngine;

public class Apple : PickUp
{
    [SerializeField] float adjustChangeMoveSpeedAmount = 3.0f;

    protected override void OnPickUp()
    {
        if (LevelGenerator.Instance != null)
            LevelGenerator.Instance.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
    }
}
