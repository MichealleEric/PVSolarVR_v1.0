using UnityEngine;

public class PathFollower : MonoBehaviour
{
    [Header("Path Settings")]
    public Transform[] waypoints;           // Assigned via spawner
    public float moveSpeed = 5f;
    public float reachDistance = 0.1f;      // How close to consider waypoint reached

    private int currentWaypointIndex = 1;   // Start moving toward second waypoint
    private bool isMoving;
    private bool isInitialized;

    /// <summary>
    /// Call this to set the path and start movement.
    /// </summary>
    public void SetPath(Transform[] pathWaypoints)
    {
        if (pathWaypoints == null || pathWaypoints.Length < 2)
        {
            Debug.LogError("PathFollower: At least two waypoints are required.");
            Destroy(gameObject);
            return;
        }

        waypoints = pathWaypoints;
        currentWaypointIndex = 1;
        isMoving = true;
        isInitialized = true;
        
        // Log for debugging
        Debug.Log($"PathFollower started on {gameObject.name}, {waypoints.Length} waypoints");
    }

    private void Update()
    {
        if (!isMoving || !isInitialized) return;

        // Check if we have more waypoints to traverse
        if (currentWaypointIndex < waypoints.Length)
        {
            Vector3 targetPos = waypoints[currentWaypointIndex].position;
            
            // Move toward the current target
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

            // Check if we've reached the target
            if (Vector3.Distance(transform.position, targetPos) <= reachDistance)
            {
                currentWaypointIndex++;
                Debug.Log($"{gameObject.name} reached waypoint {currentWaypointIndex - 1}, now heading to {currentWaypointIndex}");
            }
        }
        else
        {
            // No more waypoints → destroy this object
            Debug.Log($"{gameObject.name} completed path, destroying");
            Destroy(gameObject);
        }
    }
}