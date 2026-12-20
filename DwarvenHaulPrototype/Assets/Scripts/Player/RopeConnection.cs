using UnityEngine;

public class RopeConnection : MonoBehaviour
{
    [Header("Connections")]
    [SerializeField] Rigidbody2D bodyA;
    [SerializeField] Vector2 anchorA;
    [SerializeField] Rigidbody2D bodyB;
    [SerializeField] Vector2 anchorB;
    [Header("Constraints")]
    [SerializeField] float limit;
    [Header("Rendering")]
    [SerializeField] LineRenderer lineRenderer;
    [SerializeField, Min(1)] int segments;
    [SerializeField] float width;
    [SerializeField, Range(0f, 1f)] float maxSlack;

    void Update()
    {
        // Redraw line every frame
        if (lineRenderer != null)
        {
            CalculateLinePoints();
        }
    }

    void FixedUpdate()
    {
        // Update limits every physics step
        EnforceLimit();
    }

    void CalculateLinePoints()
    {
        // Transform the local anchor points to worldspace
        Vector3 pointA = bodyA.transform.TransformPoint(anchorA);
        Vector3 pointB = bodyB.transform.TransformPoint(anchorB);

        // Using Pythagoras, calculate how tall the y offset (slack) should be
        // to achieve a hypotenus of half the rope length limit
        float hypotenuse = limit / 2f;
        Vector3 centre = (pointB - pointA) / 2f;
        float length = Mathf.Clamp(centre.x, -hypotenuse, hypotenuse);
        float slack = Mathf.Sqrt(Mathf.Pow(hypotenuse, 2) - Mathf.Pow(length, 2));
        slack = Mathf.Clamp(slack, 0, maxSlack * limit / 2f);
        centre += new Vector3(pointA.x, pointA.y - slack, 0);

        // Set the line width and position count
        lineRenderer.positionCount = segments + 1;
        lineRenderer.startWidth = lineRenderer.endWidth = width;

        // Interpolate along the rope segments and calculate positions
        Vector3[] points = new Vector3[segments + 1];
        for (int i = 0; i < segments + 1; i += 1)
        {
            float interpolation = i / (float)segments;

            Vector3 point = Vector3.Lerp(
                Vector3.Lerp(pointA, centre, interpolation),
                Vector3.Lerp(centre, pointB, interpolation),
                interpolation
                );

            points[i] = point;
        }
        lineRenderer.SetPositions(points);
    }

    void EnforceLimit()
    {
        // Transform the local anchor points to worldspace
        Vector2 pointA = bodyA.transform.TransformPoint(anchorA);
        Vector2 pointB = bodyB.transform.TransformPoint(anchorB);

        // Get the rigibody offset and calculate the distance and magnitude of it
        Vector2 offset = pointB - pointA;
        float distance = offset.magnitude;
        Vector2 direction = offset.normalized;

        // If both rigidbodies are within the rope limits, don't attempt to resolve
        if (distance <= limit) return;

        // Calculate inverse mass of rigidbodies
        // (could calculate at start but mass could change when gem being held so easier to just do each update)
        float invMassA = (bodyA.bodyType == RigidbodyType2D.Dynamic) ? 1f / bodyA.mass : 0f;
        float invMassB = (bodyB.bodyType == RigidbodyType2D.Dynamic) ? 1f / bodyB.mass : 0f;
        float totalInvMass = invMassA + invMassB;

        // If both bodies are immovable (both have 0 mass) then return
        if (totalInvMass == 0f) return;

        // Correct positions based on mass
        Vector2 correction = direction * (distance - limit) / totalInvMass;
        bodyA.position += invMassA * correction;
        bodyB.position -= invMassB * correction;

        // Calculate velocity along the normal vector of the rope
        Vector2 relativeVelocity = bodyB.linearVelocity - bodyA.linearVelocity;
        float normalVecVelocity = Vector2.Dot(relativeVelocity, direction);

        // Ensure that the rigidbodies are moving away from each other 
        if (normalVecVelocity > 0f)
        {
            // Apply velocity based on mass to move rigidbodies towards each other
            Vector2 impulse = direction * (normalVecVelocity / totalInvMass);
            bodyA.linearVelocity += invMassA * impulse;
            bodyB.linearVelocity -= invMassB * impulse;
        }
    }
}
