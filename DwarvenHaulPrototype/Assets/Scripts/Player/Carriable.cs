using UnityEngine;

// Something a Carrier can pick up, a dwarf or an object like the gem
[RequireComponent(typeof(Rigidbody2D))]
public class Carriable : MonoBehaviour
{
    // Only dwarves have these two, they stay null on objects
    PlayerController controller;
    Carrier ownCarrier;

    Carrier carriedBy;
    Transform originalParent;

    public Rigidbody2D Body { get; private set; }
    public BoxCollider2D BodyCollider { get; private set; }

    public bool IsCarried => carriedBy != null;

    // a dwarf who is carrying something can not be picked up
    public bool CanBePickedUp => !IsCarried && (ownCarrier == null || !ownCarrier.IsCarrying);

    void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
        BodyCollider = GetComponentInChildren<BoxCollider2D>();
        controller = GetComponent<PlayerController>();
        ownCarrier = GetComponent<Carrier>();
    }

    // Turns off movement and physics, and follows the carrier
    public void AttachTo(Carrier carrier, Vector2 holdOffset)
    {
        carriedBy = carrier;

        if (controller != null) controller.enabled = false;
        Body.linearVelocity = Vector2.zero;
        Body.simulated = false;

        originalParent = transform.parent;
        transform.SetParent(carrier.transform);
        transform.localPosition = holdOffset;
    }

    // A carried dwarf can get out on their own
    public void BreakFree()
    {
        if (IsCarried) carriedBy.Drop();
    }

    // Turns movement and physics back on, starting at this position and velocity
    public void Detach(Vector2 position, Vector2 velocity)
    {
        carriedBy = null;

        transform.SetParent(originalParent);
        transform.position = new Vector3(position.x, position.y, transform.position.z);

        Body.simulated = true;
        Body.linearVelocity = velocity;
        if (controller != null) controller.enabled = true;
    }
}
