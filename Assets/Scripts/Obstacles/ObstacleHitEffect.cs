using UnityEngine;

public class ObstacleHitEffect : MonoBehaviour, IPlayerHittable
{
    public HitType hitType;
    [SerializeField] private string hitTrigger = "Hit";   // 播放的 Animator Trigger
    [SerializeField] private float stunTime = 0.5f;        // 硬直时间（可选）
    [SerializeField] private float slowPercent = 0f;       // 减速（可选）

    public void OnPlayerHit(PlayerCollisionHandler other)
    {
        if (other.CompareTag(GameTags.Player))
        {
            other.ApplyHit(new HitInfo(hitType, hitTrigger, stunTime, slowPercent));
        }
        
    }

}
