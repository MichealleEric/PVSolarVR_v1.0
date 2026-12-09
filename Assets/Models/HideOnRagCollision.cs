using UnityEngine;

/// <summary>
/// Hides an assigned game object after a delay when a collider is entered by an object with tag "Rag".
/// Shows a UI element after the target object is deactivated.
/// </summary>
[RequireComponent(typeof(Collider))]
public class HideOnRagCollision : MonoBehaviour
{
    [Header("Target Settings")]
    [Tooltip("The game object to hide after delay")]
    [SerializeField] private GameObject targetObject;

    [Tooltip("Duration in seconds before hiding the target object")]
    [SerializeField] private float hideDelay = 2f;

    [Header("UI Settings")]
    [Tooltip("The UI element to show after target is hidden")]
    [SerializeField] private GameObject uiElement;

    private bool isTriggered = false;
    private Collider triggerCollider;

    void Start()
    {
        triggerCollider = GetComponent<Collider>();
        
        // Ensure collider is set as trigger
        if (!triggerCollider.isTrigger)
        {
            Debug.LogWarning($"[HideOnRagCollision] Collider on '{gameObject.name}' is not set as Trigger. Enabling automatically.");
            triggerCollider.isTrigger = true;
        }

        // Ensure UI is hidden initially
        if (uiElement != null)
        {
            uiElement.SetActive(false);
        }

        Debug.Log($"[HideOnRagCollision] Initialized. Waiting for object with tag 'Rag' to enter trigger.");
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[HideOnRagCollision] OnTriggerEnter: '{other.gameObject.name}' with tag '{other.tag}'");
        
        if (isTriggered) return;

        if (other.CompareTag("Rag"))
        {
            isTriggered = true;
            Debug.Log($"[HideOnRagCollision] Rag detected! Will hide '{targetObject.name}' in {hideDelay} seconds.");
            Invoke(nameof(HideTargetAndShowUI), hideDelay);
        }
    }

    void HideTargetAndShowUI()
    {
        Debug.Log($"[HideOnRagCollision] Hiding target object and showing UI.");
        
        // Hide the target object
        if (targetObject != null)
        {
            targetObject.SetActive(false);
            Debug.Log($"[HideOnRagCollision] '{targetObject.name}' has been hidden.");
        }
        else
        {
            Debug.LogError("[HideOnRagCollision] Target object is not assigned!");
        }

        // Show the UI element
        if (uiElement != null)
        {
            uiElement.SetActive(true);
            Debug.Log($"[HideOnRagCollision] UI element '{uiElement.name}' is now visible.");
        }
        else
        {
            Debug.LogWarning("[HideOnRagCollision] UI element is not assigned.");
        }
    }
}
