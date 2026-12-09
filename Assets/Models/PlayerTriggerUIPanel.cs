using UnityEngine;

/// <summary>
/// Attach this script to a GameObject with a BoxCollider (or any Collider) marked as Trigger.
/// When the player enters the collider, the assigned UI panel is shown and the trigger object is destroyed.
/// </summary>
public class PlayerTriggerUIPanel : MonoBehaviour
{
    [Header("Collider Settings")]
    [Tooltip("The collider that triggers the panel. If not assigned, the collider on this GameObject will be used.")]
    [SerializeField] private Collider triggerCollider;

    [Header("UI Panel")]
    [Tooltip("The UI panel to show when the player enters the trigger.")]
    [SerializeField] private GameObject uiPanel;

    [Header("Player Detection")]
    [Tooltip("The tag used to identify the player object.")]
    [SerializeField] private string playerTag = "Player";

    [Header("Destruction")]
    [Tooltip("If true, the entire GameObject is destroyed. If false, only the collider component is disabled.")]
    [SerializeField] private bool destroyGameObject = true;

    private bool hasTriggered = false;

    private void Awake()
    {
        // If no specific collider was assigned, try to get one from this GameObject
        if (triggerCollider == null)
        {
            triggerCollider = GetComponent<Collider>();
            if (triggerCollider == null)
            {
                Debug.LogError("PlayerTriggerUIPanel: No Collider assigned or found on this GameObject. Please add a Collider (e.g., BoxCollider) and set it as a trigger.");
                enabled = false;
                return;
            }
        }

        // Ensure the collider is a trigger (recommended for detection without physics interaction)
        if (!triggerCollider.isTrigger)
        {
            Debug.LogWarning("PlayerTriggerUIPanel: The collider is not set as a trigger. For best results, check 'Is Trigger' in the inspector.");
        }

        // Validate UI Panel assignment
        if (uiPanel == null)
        {
            Debug.LogError("PlayerTriggerUIPanel: No UI Panel assigned. Please assign a GameObject (usually a Panel or Canvas group) in the inspector.");
            enabled = false;
        }
        else
        {
            // Start with the panel hidden
            uiPanel.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only trigger once
        if (hasTriggered) return;

        // Check if the entering object has the player tag
        if (other.CompareTag(playerTag))
        {
            hasTriggered = true;

            // Show the UI panel
            if (uiPanel != null)
            {
                uiPanel.SetActive(true);
                Debug.Log("Player entered trigger zone. UI Panel shown.");
            }

            // Destroy or disable the trigger
            if (destroyGameObject)
            {
                Destroy(gameObject);
                Debug.Log("Trigger GameObject destroyed.");
            }
            else
            {
                triggerCollider.enabled = false;
                Debug.Log("Trigger collider disabled (GameObject not destroyed).");
            }
        }
    }
}