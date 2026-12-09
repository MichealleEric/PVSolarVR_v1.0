using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class WirePlug : MonoBehaviour
{
    [Header("── Identity ─────────────────────")]
    public string cableType = "PV_To_Controller";

    [Header("── Source ───────────────────────")]
    [Tooltip("The terminal this wire starts from")]
    public Transform sourceTerminal;

    [Header("── Line Renderer ────────────────")]
    public LineRenderer lineRenderer;

    [Header("── Current Flow ─────────────────")]
    [Tooltip("Drag the CurrentFlowAnimator object here")]
    public CurrentFlowAnimator flowAnimator;

    // ── Private ───────────────────────────────────────────
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable _grab;
    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor _connectedSocket;
    private bool _isConnected = false;
    private bool _isHeld      = false;

    // ──────────────────────────────────────────────────────
    void Awake()
    {
        _grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        _grab.selectEntered.AddListener(OnGrabbed);
        _grab.selectExited.AddListener(OnReleased);

        // Hide line at start
        if (lineRenderer != null)
            lineRenderer.enabled = false;
    }

    void Start()
{
    // Freeze plug at source terminal position
    PlaceAtSource();

    // Lock rigidbody in place
    Rigidbody rb = GetComponent<Rigidbody>();
    if (rb != null)
    {
        rb.isKinematic      = true;
        rb.linearVelocity   = Vector3.zero;
        rb.angularVelocity  = Vector3.zero;
    }
}

void PlaceAtSource()
{
    if (sourceTerminal == null) return;
    transform.position = sourceTerminal.position + Vector3.up * 0.06f;
    transform.rotation = sourceTerminal.rotation;
}

    void Update()
    {
        if (_isConnected) return;

        // Stretch line from source to plug while held
        if (_isHeld && lineRenderer != null && sourceTerminal != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, sourceTerminal.position);
            lineRenderer.SetPosition(1, transform.position);
        }
    }

    // ── Grab events ───────────────────────────────────────
    void OnGrabbed(SelectEnterEventArgs args)
    {
        _isHeld = true;

        // If grabbed from a socket, detach it
        if (_connectedSocket != null)
        {
            _connectedSocket = null;
            _isConnected = false;
        }
    }

    void OnReleased(SelectExitEventArgs args)
    {
        _isHeld = false;

        // XRSocketInteractor handles snap automatically
        // We just wait for OnSocketConnected to fire
        if (!_isConnected)
        {
            // No socket caught it — return to source
            ReturnToSource();
        }
    }

    // ── Called by XRSocketInteractor Select Entered event ─
    public void OnSocketConnected(SelectEnterEventArgs args)
    {
        _isConnected = true;
        _connectedSocket = args.interactorObject as UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor;

        // Lock line to final route
        if (lineRenderer != null && sourceTerminal != null
            && _connectedSocket != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, sourceTerminal.position);
            lineRenderer.SetPosition(1,
                _connectedSocket.transform.position);
        }

        // Start current flow animation
        if (flowAnimator != null)
            flowAnimator.StartFlow(
                sourceTerminal.position,
                _connectedSocket.transform.position);

        // Notify InstallationManager
        if (InstallationManager.Instance != null)
            InstallationManager.Instance.ReportCableConnected(cableType);

        Debug.Log("[WirePlug] Connected: " + cableType);
    }

    void ReturnToSource()
    {
        if (lineRenderer != null)
            lineRenderer.enabled = false;

        if (sourceTerminal != null)
        {
            transform.position = sourceTerminal.position;
            transform.rotation = sourceTerminal.rotation;
        }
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