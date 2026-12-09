using UnityEngine;


[RequireComponent(typeof(SphereCollider))]
public class SnapMount : MonoBehaviour
{
    [Header("── Identity ─────────────────────")]
    [Tooltip("Must match the Tag on the component that belongs here")]
    public string acceptedTag = "Inverter";

    [Header("── Step Gate ────────────────────")]
    [Tooltip("Snap only activates once this step is reached")]
    public InstallationManager.InstallStep requiredStep;

    [Header("── Ghost ────────────────────────")]
    [Tooltip("Transparent duplicate showing where component goes")]
    public GameObject ghostObject;

    // ── Private ───────────────────────────────────────────
    private SphereCollider _trigger;
    private bool _isOccupied = false;

    // ──────────────────────────────────────────────────────
    void Awake()
    {
        // Configure the sphere collider as a trigger automatically
        _trigger           = GetComponent<SphereCollider>();
        _trigger.isTrigger = true;
        _trigger.radius    = 0.5f; // generous radius — easier to snap
    }

    void Start()
    {
        if (ghostObject != null)
            ghostObject.SetActive(true);
    }

    // Fires every frame while any collider overlaps this trigger
    void OnTriggerStay(Collider other)
    {
        if (_isOccupied) return;

        // Check step gate — is the user at the right step yet?
        if (InstallationManager.Instance == null) return;
        if (!InstallationManager.Instance.HasReached(requiredStep)) return;

        // Check if the overlapping object has the right tag
        if (!other.CompareTag(acceptedTag)) return;

        // Check it is not currently held by the player
        UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab =
            other.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        if (grab != null && grab.isSelected) return;

        // All checks passed — snap it
        SnapObject(other.gameObject);
    }

    void SnapObject(GameObject obj)
    {
        _isOccupied = true;

        // Move to exact installed position and rotation
        obj.transform.SetPositionAndRotation(
            transform.position,
            transform.rotation);

        // Lock in place — disable grab
        UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grab =
            obj.GetComponentInParent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grab != null) grab.enabled = false;

        // Freeze physics
        Rigidbody rb = obj.GetComponentInParent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity  = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic     = true;
        }

        // Hide ghost
        if (ghostObject != null)
            ghostObject.SetActive(false);

        // Notify InstallationManager
        InstallationManager.Instance.ReportSnapped(
            obj.tag.Contains("_")
            ? obj.tag.Split('_')[0]
            : obj.tag);

        Debug.Log("[SnapMount] Snapped: " + obj.name
                  + " → " + gameObject.name);
    }

    // Scene View gizmo — yellow when waiting, green when filled
    void OnDrawGizmos()
    {
        Gizmos.color = _isOccupied
            ? new Color(0f, 1f, 0f, 0.25f)
            : new Color(1f, 1f, 0f, 0.25f);
        Gizmos.DrawSphere(transform.position, 0.5f);
    }
}