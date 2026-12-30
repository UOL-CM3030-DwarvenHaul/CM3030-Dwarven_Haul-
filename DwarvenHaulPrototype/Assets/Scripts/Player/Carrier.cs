using UnityEngine;
using UnityEngine.InputSystem;

// Lets a dwarf pick up the closest Carriable with Interact
// While carrying, short press drops it, long press throws it, both on release
[RequireComponent(typeof(Rigidbody2D), typeof(Carriable))]
public class Carrier : MonoBehaviour
{
    [Tooltip("world units from this dwarf centre to the edge of the target")]
    [SerializeField] float pickupRange = 1f;

    [Tooltip("where the carried object sits, relative to this dwarf")]
    [SerializeField] Vector2 holdOffset = new Vector2(0f, 1f);

    [Header("Throwing")]
    [Tooltip("seconds Interact must be held to throw instead of drop")]
    [SerializeField] float throwHoldTime = 0.3f;

    [Tooltip("throw speed in units/s, x = in the facing direction, y = up")]
    [SerializeField] Vector2 throwVelocity = new Vector2(10f, 13f);

    Rigidbody2D rb;
    Carriable self;
    BoxCollider2D carriedCollider;

    Carriable carried;
    float facing = 1f;

    // When Interact was pressed while carrying, null if there is no such press
    float? pressStartTime;

    public bool IsCarrying => carried != null;

    Vector2 HoldPosition => rb.position + holdOffset;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        self = GetComponent<Carriable>();
    }

    void Start()
    {
        carriedCollider = gameObject.AddComponent<BoxCollider2D>();
        carriedCollider.enabled = false;
    }

    void OnMove(InputValue value)
    {
        float direction = value.Get<float>();
        if (direction != 0f) facing = Mathf.Sign(direction);
    }

    void OnInteract(InputValue value)
    {
        // Interact action needs "Press And Release" in PlayerInputActions
        if (value.isPressed) OnInteractPressed();
        else OnInteractReleased();
    }

    void OnInteractPressed()
    {
        if (self.IsCarried)
        {
            self.BreakFree();
        }
        else if (IsCarrying)
        {
            // Drop or throw is decided on release
            pressStartTime = Time.time;
        }
        else
        {
            TryPickUp();
        }
    }

    void OnInteractReleased()
    {
        // Ignores the release of the press that picked up or broke free
        if (pressStartTime == null) return;

        if (Time.time - pressStartTime.Value >= throwHoldTime) Throw();
        else Drop();
    }

    void TryPickUp()
    {
        Carriable target = FindClosestCarriable();
        if (target == null) return;

        // Needs room, otherwise the carried object would end up inside a wall
        if (!HasRoom(HoldPosition, target)) return;

        carried = target;
        target.AttachTo(this, holdOffset);

        BoxCollider2D body = target.BodyCollider;
        // chcek for layer, so that the gem
        int layer = body.gameObject.layer;
        carriedCollider.excludeLayers = ~Physics2D.GetLayerCollisionMask(layer);
        carriedCollider.size = body.size;
        carriedCollider.edgeRadius = body.edgeRadius;
        carriedCollider.offset = holdOffset + body.offset;
        carriedCollider.sharedMaterial = body.sharedMaterial;
        carriedCollider.enabled = true;
    }

    public void Drop()
    {
        Release(HoldPosition, rb.linearVelocity);
    }

    void Throw()
    {
        // Keep running speed, and never throw slower, otherwise dwarf would run or jump into it
        Vector2 velocity;
        velocity.x = facing * throwVelocity.x + rb.linearVelocityX;
        velocity.y = Mathf.Max(throwVelocity.y, rb.linearVelocityY);

        Release(HoldPosition, velocity);
    }

    void Release(Vector2 position, Vector2 velocity)
    {
        Carriable target = carried;

        // Also cancels a throw in progress when the carried dwarf breaks free
        pressStartTime = null;
        carriedCollider.enabled = false;
        carried = null;
        target.Detach(position, velocity);
    }

    Carriable FindClosestCarriable()
    {
        Carriable closest = null;
        float closestDistance = float.PositiveInfinity;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(rb.position, pickupRange))
        {
            Rigidbody2D body = hit.attachedRigidbody;
            if (body == null || body == rb) continue;
            if (!body.TryGetComponent(out Carriable target) || !target.CanBePickedUp) continue;

            float distance = Vector2.Distance(rb.position, body.position);
            if (distance < closestDistance)
            {
                closest = target;
                closestDistance = distance;
            }
        }
        return closest;
    }

    // True if the target fits at this position without overlapping anything it collides with
    bool HasRoom(Vector2 position, Carriable target)
    {
        // Slightly smaller than the target, so touching the floor or a wall does not
        const float skin = 0.05f;
        BoxCollider2D body = target.BodyCollider;
        Vector2 size = body.size + 2f * (body.edgeRadius - skin) * Vector2.one;

        foreach (Collider2D hit in Physics2D.OverlapBoxAll(position + body.offset, size, 0f))
        {
            if (hit.isTrigger) continue;
            if (hit.attachedRigidbody == rb || hit.attachedRigidbody == target.Body) continue;
            if (Physics2D.GetIgnoreLayerCollision(hit.gameObject.layer, body.gameObject.layer)) continue;
            return false;
        }
        return true;
    }
}
