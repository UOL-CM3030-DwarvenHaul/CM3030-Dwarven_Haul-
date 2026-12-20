using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float movementSpeed;
    [SerializeField] float jumpForce;

    float movementDirection;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.AddForceX(movementSpeed * movementDirection, ForceMode2D.Impulse);
    }

    void OnMove(InputValue value)
    {
        movementDirection = value.Get<float>();
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            rb.AddForceY(jumpForce, ForceMode2D.Impulse);
        }
    }

    void OnInteract(InputValue value)
    {

    }
}
