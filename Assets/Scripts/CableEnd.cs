using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class CableEnd : MonoBehaviour
{
    [Header("── Cable Identity ───────────────")]
    public string cableType = "PV_To_Controller";

    [Header("── Source ───────────────────────")]
    [Tooltip("Fixed end — where this cable originates from")]
    public Transform sourceTerminal;

    [Header("── Line Renderer ────────────────")]
    public LineRenderer lineRenderer;

    [Header("── Snap Radius ──────────────────")]
    [Range(0.05f, 0.5f)]
    public float snapRadius = 0.2f;

    // ── Private ───────────────────────────────────────────
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable _grab;
    private Rigidbody          _rb;
    private bool _isConnected = false;
    private bool _isHeld      = false;

    // ──────────────────────────────────────────────────────
    void Awake()
    {
        _grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        _rb   = GetComponent<Rigidbody>();

        _grab.selectEntered.AddListener(OnGrabbed);
        _grab.selectExited.AddListener(OnReleased);

        // Ensure kinematic at start — no physics movement
        if (_rb != null)
        {
            _rb.isKinematic = true;
            _rb.useGravity  = false;
        }

        // Hide line at start
        if (lineRenderer != null)
        {
            lineRenderer.enabled      = false;
            lineRenderer.positionCount = 2;
        }
    }

    // ── Place plug at source terminal on scene start ──────
    void Start()
    {
        PlaceAtSource();
    }

    void PlaceAtSource()
    {
        if (sourceTerminal == null) return;

        // Move directly — no physics, just teleport
        transform.position = sourceTerminal.position
                             + Vector3.up * 0.05f; // tiny lift above terminal
        transform.rotation = sourceTerminal.rotation;
    }

    // ── Update — only runs while held ─────────────────────
    void Update()
    {
        if (!_isHeld || _isConnected) return;
        if (lineRenderer == null || sourceTerminal == null) return;

        // Stretch cable from source to plug
        lineRenderer.SetPosition(0, sourceTerminal.position);
        lineRenderer.SetPosition(1, transform.position);
    }

    // ── Grab events ───────────────────────────────────────
    void OnGrabbed(SelectEnterEventArgs args)
    {
        _isHeld = true;

        // Show line as soon as plug is picked up
        if (lineRenderer != null)
            lineRenderer.enabled = true;
    }

    void OnReleased(SelectExitEventArgs args)
    {
        _isHeld = false;

        if (_isConnected) return;

        // Check for a valid terminal nearby
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            snapRadius);

        bool connected = false;

        foreach (Collider hit in hits)
        {
            Terminal terminal = hit.GetComponent<Terminal>();
            if (terminal == null) continue;

            if (terminal.TryConnect(cableType))
            {
                ConnectTo(terminal);
                connected = true;
                break;
            }
        }

        // No valid terminal found — return to source
        if (!connected)
        {
            if (lineRenderer != null)
                lineRenderer.enabled = false;

            PlaceAtSource();
        }
    }

    // ── Connect ───────────────────────────────────────────
    void ConnectTo(Terminal terminal)
    {
        _isConnected = true;

        // Snap to terminal
        transform.SetPositionAndRotation(
            terminal.transform.position,
            terminal.transform.rotation);

        // Lock permanently
        if (_rb != null)
        {
            _rb.isKinematic     = true;
            _rb.linearVelocity  = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
        }

        // Disable grab — wire is fixed
        if (_grab != null)
            _grab.enabled = false;

        // Draw final locked cable route
        if (lineRenderer != null && sourceTerminal != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, sourceTerminal.position);
            lineRenderer.SetPosition(1, terminal.transform.position);
        }

        // Start energy glow
        EnergyFlowPulse pulse = GetComponent<EnergyFlowPulse>();
        if (pulse != null) pulse.enabled = true;

        // Notify InstallationManager
        if (InstallationManager.Instance != null)
            InstallationManager.Instance.ReportCableConnected(cableType);

        Debug.Log("[CableEnd] Connected: " + cableType
                  + " → " + terminal.gameObject.name);
    }

    // ── Gizmos ────────────────────────────────────────────
    void OnDrawGizmos()
    {
        Gizmos.color = _isConnected
            ? new Color(0f, 1f, 0f, 0.25f)
            : new Color(0f, 0.7f, 1f, 0.25f);
        Gizmos.DrawSphere(transform.position, snapRadius);
    }

    void OnDestroy()
    {
        if (_grab != null)
        {
            _grab.selectEntered.RemoveListener(OnGrabbed);
            _grab.selectExited.RemoveListener(OnReleased);
        }
    }
}