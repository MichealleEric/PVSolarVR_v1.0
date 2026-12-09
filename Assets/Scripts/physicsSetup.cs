using UnityEngine;

public class PhysicsSetup : MonoBehaviour
{
    void Awake()
    {
        // Ignore collisions between Default layer objects
        // and Ignore Raycast layer — prevents ghosts interfering
        Physics.IgnoreLayerCollision(0, 2, true);

        // Optional: reduce physics timestep for smoother
        // collision resolution on Quest
        Time.fixedDeltaTime = 0.02f;
    }
}