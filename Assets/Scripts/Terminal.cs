using UnityEngine;

public class Terminal : MonoBehaviour
{
    [Header("── Identity ─────────────────────")]
    [Tooltip("Must match CableEnd.cableType exactly")]
    public string acceptedCableType = "PV_To_Controller";

    [Header("── Indicator Light ────────────────")]
    public Light indicatorLight;

    [Header("── Visual Feedback ──────────────")]
    [Tooltip("Renderer on this terminal — changes colour when connected")]
    public Renderer terminalRenderer;
    public Color disconnectedColor = Color.red;
    public Color connectedColor    = Color.green;

    [Header("── Snap Distance ───────────────")]
    [Range(0.05f, 0.5f)]
    public float snapRadius = 0.15f;

    // ── State ─────────────────────────────────────────────
    public bool IsConnected { get; private set; } = false;

    // ──────────────────────────────────────────────────────
    void Start()
    {
        SetColour(disconnectedColor);
    }

    // Called by CableEnd when it snaps to this terminal
    public bool TryConnect(string incomingCableType)
    {
        if (IsConnected) return false;
        if (incomingCableType != acceptedCableType) return false;

        IsConnected = true;
        SetColour(connectedColor);
        Debug.Log("[Terminal] Connected: " + acceptedCableType
                  + " at " + gameObject.name);
        return true;
    }
    
    private void SetColour(Color c)
{
    if (terminalRenderer != null)
        terminalRenderer.material.color = c;

    // Light matches terminal colour
    if (indicatorLight != null)
    {
        indicatorLight.color = c;
        // Turn light off when connected — no longer needs attention
        indicatorLight.enabled = (c != connectedColor);
    }
}
    // ── Gizmo — visible in Scene View ─────────────────────
    void OnDrawGizmos()
    {
        Gizmos.color = IsConnected
            ? new Color(0f, 1f, 0f, 0.4f)
            : new Color(1f, 0f, 0f, 0.4f);
        Gizmos.DrawSphere(transform.position, snapRadius);
    }
}