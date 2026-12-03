using UnityEngine;
using UnityEngine.InputSystem;

public enum Facing
{
    Right = 1,
    Left = -1,
}

[RequireComponent(typeof(Rigidbody2D))]
public class Movement : MonoBehaviour
{
    private Rigidbody2D rb;
    public Facing facing = Facing.Right;
    public float speed = 5f;
    public InputActionReference moveAction;

    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // 1. Enable and disable the action
    private void OnEnable()
    {
        if (moveAction != null)
            moveAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null)
            moveAction.action.Disable();
    }

    // 2. Read input in Update
    private void Update()
    {
        if (moveAction != null)
        {
            moveInput = moveAction.action.ReadValue<Vector2>();
        }

        // Update facing direction when moving horizontally
        if (moveInput.x > 0.01f)
            facing = Facing.Right;
        else if (moveInput.x < -0.01f)
            facing = Facing.Left;
    }

    // 3. Apply physics movement in FixedUpdate
    private void FixedUpdate()
    {
        rb.linearVelocityX = moveInput.x * speed;
    }
}
