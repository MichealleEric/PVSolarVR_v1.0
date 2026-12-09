using UnityEngine;
using System.Collections;

public class TriggerHideObject : MonoBehaviour
{
    [Header("Collider Settings")]
    [Tooltip("The trigger collider on THIS GameObject.")]
    public Collider triggerCollider;

    [Tooltip("The specific collider that should trigger the hiding (e.g., player's collider).")]
    public Collider targetCollider;

    [Header("Object to Hide")]
    [Tooltip("The GameObject to hide after the target enters the trigger.")]
    public GameObject objectToHide;

    [Tooltip("How long to wait before hiding the object (in seconds). Set to 0 to hide instantly.")]
    public float displayDuration = 2f;

    [Header("Debug")]
    [Tooltip("Enable to see log messages in the Console.")]
    public bool enableDebugLogs = true;

    private Coroutine hideCoroutine;

    private void Start()
    {
        // Auto-assign trigger collider if not set
        if (triggerCollider == null)
        {
            triggerCollider = GetComponent<Collider>();
            if (triggerCollider == null)
            {
                Debug.LogError($"[TriggerHideObject] No trigger collider assigned or found on {gameObject.name}.");
                enabled = false;
                return;
            }
        }

        // Validate trigger collider is actually a trigger
        if (!triggerCollider.isTrigger)
        {
            Debug.LogError($"[TriggerHideObject] Collider '{triggerCollider.name}' on {gameObject.name} is NOT a trigger. Please check 'Is Trigger'.");
            enabled = false;
            return;
        }

        // Validate target collider
        if (targetCollider == null)
        {
            Debug.LogError($"[TriggerHideObject] Target collider is not assigned on {gameObject.name}.");
            enabled = false;
            return;
        }

        // Validate object to hide
        if (objectToHide == null)
        {
            Debug.LogError($"[TriggerHideObject] Object to hide is not assigned on {gameObject.name}.");
            enabled = false;
            return;
        }

        // Ensure the object starts visible (as requested)
        objectToHide.SetActive(true);
        if (enableDebugLogs)
            Debug.Log($"[TriggerHideObject] Initialized. '{objectToHide.name}' is visible. Waiting for {targetCollider.name} to enter trigger.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (enableDebugLogs)
            Debug.Log($"[TriggerHideObject] OnTriggerEnter called. Entering collider: {other.name} (tag: {other.tag})");

        // Check if the entering collider is exactly the target collider
        if (other == targetCollider)
        {
            if (enableDebugLogs)
                Debug.Log($"[TriggerHideObject] Target collider '{targetCollider.name}' entered the trigger. Will hide '{objectToHide.name}' after {displayDuration} seconds.");

            // Ensure the object is visible (in case it was hidden earlier)
            objectToHide.SetActive(true);

            // Cancel any existing hide timer to reset it
            if (hideCoroutine != null)
            {
                StopCoroutine(hideCoroutine);
                if (enableDebugLogs)
                    Debug.Log($"[TriggerHideObject] Stopped previous hide coroutine. Timer reset.");
            }

            // Start new hide coroutine
            hideCoroutine = StartCoroutine(HideObjectAfterDelay());
        }
        else
        {
            if (enableDebugLogs)
                Debug.Log($"[TriggerHideObject] Ignored '{other.name}' because it is not the assigned target collider.");
        }
    }

    private IEnumerator HideObjectAfterDelay()
    {
        if (enableDebugLogs)
            Debug.Log($"[TriggerHideObject] Hide coroutine started. Will hide after {displayDuration} seconds.");

        if (displayDuration <= 0f)
        {
            // Hide immediately
            if (enableDebugLogs)
                Debug.Log($"[TriggerHideObject] Duration is 0 or less, hiding immediately.");
            objectToHide?.SetActive(false);
            hideCoroutine = null;
            yield break;
        }

        yield return new WaitForSeconds(displayDuration);

        if (objectToHide != null)
        {
            objectToHide.SetActive(false);
            if (enableDebugLogs)
                Debug.Log($"[TriggerHideObject] '{objectToHide.name}' hidden after {displayDuration} seconds.");
        }
        else
        {
            Debug.LogWarning($"[TriggerHideObject] Object to hide was destroyed before the timer completed.");
        }

        hideCoroutine = null;
    }

    // Optional: Draw gizmo to visualize the trigger zone in the editor
    private void OnDrawGizmos()
    {
        if (triggerCollider != null)
        {
            Gizmos.color = Color.green;
            if (triggerCollider is BoxCollider box)
            {
                Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, transform.lossyScale);
                Gizmos.DrawWireCube(box.center, box.size);
            }
            else
            {
                Gizmos.DrawWireCube(triggerCollider.bounds.center, triggerCollider.bounds.size);
            }
        }
    }
}