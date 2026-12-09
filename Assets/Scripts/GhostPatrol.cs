

using UnityEngine;

public class GhostPatrol : MonoBehaviour
{
    [Header("Patrol Points")]
    public Transform pointA;
    public Transform pointB;

    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Floating Animation")]
    public float floatHeight = 0.2f;
    public float floatSpeed = 2f;

    private Transform targetPoint;
    private float startingY;

    void Start()
    {
        // Set the starting patrol target
        targetPoint = pointB;

        // Remember the ghost's starting height
        startingY = transform.position.y;
    }

    void Update()
    {
        if (pointA == null || pointB == null)
            return;

        // Move horizontally toward the current patrol point
        Vector2 targetPosition = new Vector2(
            targetPoint.position.x,
            transform.position.y
        );

        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        // Switch patrol direction when reaching the target
        if (Mathf.Abs(transform.position.x - targetPoint.position.x) < 0.05f)
        {
            targetPoint = targetPoint == pointA ? pointB : pointA;
        }

        // Apply floating animation
        float newY = startingY +
                     Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );
    }
}

