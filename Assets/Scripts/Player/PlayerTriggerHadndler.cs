using UnityEngine;

public class PlayerTriggerHadndler : MonoBehaviour
{
    [SerializeField] private PlayerCollisionHandler collisionHandler;

    private void Awake()
    {
        if (collisionHandler == null)
            collisionHandler = GetComponent<PlayerCollisionHandler>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IPlayerHittable hittable))
            hittable.OnPlayerHit(collisionHandler);
        else if (other.GetComponentInParent<IPlayerHittable>() is { } parentHittable)
            parentHittable.OnPlayerHit(collisionHandler);
    }
}