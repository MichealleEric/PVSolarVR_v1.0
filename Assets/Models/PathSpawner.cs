using UnityEngine;

public class PathSpawner : MonoBehaviour
{
    [Header("Prefab & Path")]
    public GameObject prefabToSpawn;        // The prefab with PathFollower attached
    public Transform[] waypoints;           // The path all instances will follow

    [Header("Spacing")]
    public float spawnInterval = 2f;        // Time between spawns (creates spacing)
    public float startDelay = 0f;           // Delay before first spawn

    private float timer;
    private bool hasWaypoints;

    private void Start()
    {
        timer = startDelay;
        hasWaypoints = waypoints != null && waypoints.Length >= 2;
        
        if (!hasWaypoints)
        {
            Debug.LogError("PathSpawner: Need at least 2 waypoints!");
        }
        
        if (prefabToSpawn == null)
        {
            Debug.LogError("PathSpawner: No prefab assigned!");
        }
        
        // Check if prefab has PathFollower
        if (prefabToSpawn != null && prefabToSpawn.GetComponent<PathFollower>() == null)
        {
            Debug.LogError("PathSpawner: Prefab missing PathFollower component!");
        }
    }

    private void Update()
    {
        if (!hasWaypoints || prefabToSpawn == null)
            return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnInstance();
            timer = spawnInterval;
        }
    }

    private void SpawnInstance()
    {
        // Instantiate at the first waypoint with correct rotation
        Vector3 spawnPosition = waypoints[0].position;
        Quaternion spawnRotation = Quaternion.identity;
        
        // Optionally face the direction of the second waypoint
        if (waypoints.Length > 1)
        {
            Vector3 direction = (waypoints[1].position - waypoints[0].position).normalized;
            if (direction != Vector3.zero)
            {
                spawnRotation = Quaternion.LookRotation(direction);
            }
        }

        GameObject newInstance = Instantiate(prefabToSpawn, spawnPosition, spawnRotation);
        PathFollower follower = newInstance.GetComponent<PathFollower>();

        if (follower != null)
        {
            // Pass waypoints and start movement
            follower.SetPath(waypoints);
        }
        else
        {
            Debug.LogError("Spawned prefab does not have a PathFollower component!");
            Destroy(newInstance);
        }
    }
}