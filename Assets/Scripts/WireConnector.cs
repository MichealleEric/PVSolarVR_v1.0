using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class WireConnector : MonoBehaviour
{
    [Header("── References ──────────────────")]
    public LineRenderer  lineRenderer;
    public Transform     wireBase;
    public Transform     wirePlug;

    [Header("── Identity ────────────────────")]
    public string cableType = "PV_To_Controller";

    [Header("── Target Socket ───────────────")]
    [Tooltip("The XRSocketInteractor this wire connects TO")]
    public XRSocketInteractor targetSocket;

    [Header("── Flow Animator ───────────────")]
    public CurrentFlowAnimator flowAnimator;

    // ── Private ───────────────────────────────────────────
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable _grab;
    private bool       _isConnected  = false;
    private Vector3    _plugStartPos;
    private Quaternion _plugStartRot;

    // ──────────────────────────────────────────────────────
    void Start()
    {
        _grab = wirePlug.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        // Store starting position to return plug if dropped wrong
        _plugStartPos = wirePlug.position;
        _plugStartRot = wirePlug.rotation;

        // Hide line at start
        if (lineRenderer != null)
            lineRenderer.enabled = false;

        // Subscribe to grab events on the plug
        if (_grab != null)
        {
            _grab.selectEntered.AddListener(OnPlugGrabbed);
            _grab.selectExited.AddListener(OnPlugReleased);
        }

        // Subscribe to socket connection event
        if (targetSocket != null)
            targetSocket.selectEntered.AddListener(
                OnSocketConnected);
    }

    // ── Update: draw live line while plug is held ─────────
    void Update()
    {
        if (_isConnected) return;
        if (wirePlug == null || wireBase == null) return;

        if (_grab != null && _grab.isSelected)
        {
            if (lineRenderer != null)
            {
                lineRenderer.enabled = true;
                lineRenderer.SetPosition(0, wireBase.position);
                lineRenderer.SetPosition(1, wirePlug.position);
            }
        }
    }

    // ── Plug picked up ────────────────────────────────────
    void OnPlugGrabbed(SelectEnterEventArgs args)
    {
        if (lineRenderer != null)
            lineRenderer.enabled = true;
    }

    // ── Plug released without connecting ─────────────────
    void OnPlugReleased(SelectExitEventArgs args)
    {
        if (_isConnected) return;

        // Hide line
        if (lineRenderer != null)
            lineRenderer.enabled = false;

        // Stop any remaining velocity
        Rigidbody rb = wirePlug.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity  = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // Return plug to its starting position
        wirePlug.SetPositionAndRotation(
            _plugStartPos, _plugStartRot);

        Debug.Log("[WireConnector] Plug returned: " + cableType);
    }

    // ── Socket snapped the plug in ────────────────────────
    void OnSocketConnected(SelectEnterEventArgs args)
    {
        _isConnected = true;

        // Lock line between wireBase and socket
        if (lineRenderer != null && wireBase != null
            && targetSocket != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, wireBase.position);
            lineRenderer.SetPosition(1,
                targetSocket.transform.position);
        }

        // ── Update Terminal LED ───────────────────────────
        // Find Terminal.cs on the socket object
        if (targetSocket != null)
        {
            Terminal terminal =
                targetSocket.GetComponent<Terminal>();
            if (terminal != null)
                terminal.TryConnect(cableType);

            // Find and mark TerminalIndicator on the socket
            TerminalIndicator indicator =
                targetSocket
                    .GetComponentInChildren<TerminalIndicator>();
            if (indicator != null)
                indicator.MarkConnected();
        }

        // ── Start current flow animation ──────────────────
        if (flowAnimator != null && wireBase != null
            && targetSocket != null)
        {
            flowAnimator.StartFlow(
                wireBase.position,
                targetSocket.transform.position);
        }

        // ── Notify InstallationManager ────────────────────
        if (InstallationManager.Instance != null)
            InstallationManager.Instance
                .ReportCableConnected(cableType);

        Debug.Log("[WireConnector] Connected: " + cableType);
    }

    // ── Cleanup ───────────────────────────────────────────
    void OnDestroy()
    {
        if (_grab != null)
        {
            _grab.selectEntered.RemoveListener(OnPlugGrabbed);
            _grab.selectExited.RemoveListener(OnPlugReleased);
        }

        if (targetSocket != null)
            targetSocket.selectEntered.RemoveListener(
                OnSocketConnected);
    }
}