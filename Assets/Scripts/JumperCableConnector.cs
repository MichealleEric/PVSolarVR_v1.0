using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using TMPro;

public class JumperCableConnector : MonoBehaviour
{
    [Header("── References ──────────────────")]
    public LineRenderer lineRenderer;
    public Transform    wireBase;
    public Transform    wirePlug;

    [Header("── Wiring Mode ─────────────────")]
    [Tooltip("Which battery configuration this cable creates")]
    public SystemStateManager.WiringMode wiringMode
        = SystemStateManager.WiringMode.Series;

    [Header("── Target Socket ───────────────")]
    public XRSocketInteractor targetSocket;

    [Header("── Optional Label ───────────────")]
    [Tooltip("TextMeshPro label on the plug — optional")]
    public TextMeshPro plugLabel;

    // ── Private ───────────────────────────────────────────
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable _grab;
    private bool       _isConnected = false;
    private Vector3    _plugStartPos;
    private Quaternion _plugStartRot;

    // ──────────────────────────────────────────────────────
    void Start()
    {
        _grab = wirePlug.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        _plugStartPos = wirePlug.position;
        _plugStartRot = wirePlug.rotation;

        if (lineRenderer != null)
            lineRenderer.enabled = false;

        if (_grab != null)
        {
            _grab.selectEntered.AddListener(OnGrabbed);
            _grab.selectExited.AddListener(OnReleased);
        }

        if (targetSocket != null)
            targetSocket.selectEntered.AddListener(
                OnSocketConnected);
    }

    void Update()
    {
        if (_isConnected) return;
        if (_grab == null || !_grab.isSelected) return;
        if (lineRenderer == null || wireBase == null) return;

        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, wireBase.position);
        lineRenderer.SetPosition(1, wirePlug.position);
    }

    // ── Grab events ───────────────────────────────────────
    void OnGrabbed(SelectEnterEventArgs args)
    {
        if (lineRenderer != null)
            lineRenderer.enabled = true;
    }

    void OnReleased(SelectExitEventArgs args)
    {
        if (_isConnected) return;

        if (lineRenderer != null)
            lineRenderer.enabled = false;

        // Return plug to start position
        Rigidbody rb = wirePlug.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity  = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        wirePlug.SetPositionAndRotation(
            _plugStartPos, _plugStartRot);
    }

    // ── Socket snapped the plug ───────────────────────────
    void OnSocketConnected(SelectEnterEventArgs args)
    {
        _isConnected = true;

        // Lock line to final route
        if (lineRenderer != null && wireBase != null)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, wireBase.position);
            lineRenderer.SetPosition(1,
                targetSocket.transform.position);
        }

        // Mark terminal indicator as connected
        TerminalIndicator indicator =
            targetSocket.GetComponentInChildren<TerminalIndicator>();
        if (indicator != null)
            indicator.MarkConnected();

        // Set wiring mode
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.SetWiring(wiringMode);

        // Advance installation step
        if (InstallationManager.Instance != null)
            InstallationManager.Instance
                .ReportBatteryConfigSelected();

        // Disable the other jumper cable
        DisableOtherJumper();

        Debug.Log("[JumperCable] Connected: " + wiringMode);
    }

    // ── Disable the unchosen jumper ───────────────────────
    void DisableOtherJumper()
    {
        JumperCableConnector[] all =
            FindObjectsByType<JumperCableConnector>(
                FindObjectsSortMode.None);

        foreach (JumperCableConnector j in all)
        {
            if (j != this && !j._isConnected)
            {
                j.gameObject.SetActive(false);
                Debug.Log("[JumperCable] Disabled unused: "
                    + j.gameObject.name);
            }
        }
    }

    void OnDestroy()
    {
        if (_grab != null)
        {
            _grab.selectEntered.RemoveListener(OnGrabbed);
            _grab.selectExited.RemoveListener(OnReleased);
        }

        if (targetSocket != null)
            targetSocket.selectEntered.RemoveListener(
                OnSocketConnected);
    }
}