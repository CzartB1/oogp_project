using UnityEngine;
using UnityEngine.InputSystem;

public enum Facing
{
    Right = 1, Left = -1,
}

[RequireComponent(typeof(Rigidbody2D))]
public class movement : MonoBehaviour
{

    private Rigidbody2D rb;
    public Facing facing;
    public float speed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocityX = (int)facing * speed;
    }
}
