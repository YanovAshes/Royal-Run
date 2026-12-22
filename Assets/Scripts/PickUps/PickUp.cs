using UnityEngine;

public abstract class PickUp : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100.0f;

    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameTags.Player))
        {
            OnPickUp();
            Destroy(this.gameObject);
        }
    }

    protected abstract void OnPickUp();
}
