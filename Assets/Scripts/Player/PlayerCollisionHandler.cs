using Unity.Cinemachine;
using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{

    [SerializeField] private Animator animator;
    [SerializeField] float collisionCooldown = 1.0f;
    [SerializeField] LevelGenerator levelGenerator;
    [SerializeField] float adjustChangeMoveSpeedAmount = -2.0f;
    [SerializeField] CinemachineImpulseSource cinemachineImpulse;
    [SerializeField] float cameraImpulseFore = 0.5f;

    private Cooldown hitCoolown;
    private void Awake()
    {
        hitCoolown = new Cooldown(collisionCooldown);
    }

    public void ApplyHit(HitInfo hit)
    {
        if (!hitCoolown.TryUse()) return;

        if (animator != null && !string.IsNullOrEmpty(hit.animatorTrigger))
        {
            animator.SetTrigger(hit.animatorTrigger);
            cinemachineImpulse.GenerateImpulse(cameraImpulseFore);
        }
            

        if (levelGenerator != null)
            levelGenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent(out IPlayerHittable hittable))
            hittable.OnPlayerHit(this);
        else if (collision.collider.GetComponentInParent<IPlayerHittable>() is { } parentHittable)
            parentHittable.OnPlayerHit(this);
    }
}
