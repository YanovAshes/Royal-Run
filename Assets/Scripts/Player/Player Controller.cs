using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float xClamp = 3.0f;
    [SerializeField] private float zClamp = 3.0f;
    private Vector2 movement;
    private Rigidbody rb;
    private Vector3 moveDirection;
    private Vector3 curPosition;

    private void Awake()
    {
        this.rb = this.GetComponent<Rigidbody>();
        this.curPosition = rb.position;
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }
    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
    }
    void HandleMovement()
    {
        this.curPosition = rb.position;
        moveDirection = new Vector3(movement.x, curPosition.y, movement.y) * (moveSpeed * Time.fixedDeltaTime);
        Vector3 destination = curPosition + moveDirection;
        destination.x = Mathf.Clamp(destination.x, -xClamp, xClamp);
        destination.z = Mathf.Clamp(destination.z, -zClamp, zClamp);
        rb.MovePosition(destination);
    }
}
