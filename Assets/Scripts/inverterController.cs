using UnityEngine;
using TMPro;

public class InverterController : MonoBehaviour
{
    [Header("── Display References ──────────")]
    public TextMeshProUGUI screenText;
    public Renderer        ledRenderer;

    [Header("── LED Materials ───────────────")]
    public Material ledNormal;
    public Material ledFault;

    [Header("── Measurement Points ──────────")]
    [Tooltip("DC negative terminal — used by DMM for ground fault test")]
    public Transform dcNegativeTerminal;
    [Tooltip("Inverter chassis / earth point")]
    public Transform chassisEarthPoint;

    [Header("── Display Messages ─────────────")]
    public string msgNormal     = "SYSTEM OK";
    public string msgGroundFault = "ISO FAULT\nCheck DC insulation";
    public string msgCommsFault  = "BMS COMMS ERROR\nCheck RS-485 cable";

    // ── Measurement values returned to DMM ───────────────
    // Normal: high insulation resistance (healthy)
    // Ground fault: low resistance (insulation broken down)
    [Header("── DMM Readings ─────────────────")]
    public float insulationResistance_Normal    = 1200f; // kΩ — healthy
    public float insulationResistance_Fault     = 48f;   // kΩ — fault
    public string commsReading_Normal           = "RS-485: OK";
    public string commsReading_Fault            = "RS-485: NO SIGNAL";

    // ──────────────────────────────────────────────────────
    void Start()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged += OnFaultChanged;

        UpdateDisplay(SystemStateManager.FaultState.Normal);
    }

    void OnFaultChanged(SystemStateManager.FaultState fault)
    {
        UpdateDisplay(fault);
    }

    void UpdateDisplay(SystemStateManager.FaultState fault)
    {
        switch (fault)
        {
            case SystemStateManager.FaultState.Normal:
                SetScreen(msgNormal, Color.green);
                SetLED(ledNormal);
                break;

            case SystemStateManager.FaultState.GroundFault:
                SetScreen(msgGroundFault, Color.red);
                SetLED(ledFault);
                break;

            case SystemStateManager.FaultState.CommsFault:
                SetScreen(msgCommsFault, new Color(1f, 0.5f, 0f));
                SetLED(ledFault);
                break;
        }
    }

    void SetScreen(string message, Color colour)
    {
        if (screenText == null) return;
        screenText.text  = message;
        screenText.color = colour;
    }

    void SetLED(Material mat)
    {
        if (ledRenderer == null || mat == null) return;
        ledRenderer.material = mat;
    }

    // ── Called by DigitalMultimeter ───────────────────────
    public string GetDMMReading(string measurementType)
    {
        switch (measurementType)
        {
            case "InsulationResistance":
                if (SystemStateManager.Instance != null &&
                    SystemStateManager.Instance.IsGroundFault)
                    return insulationResistance_Fault.ToString("F0") + " kΩ\n⚠ BELOW SAFE LIMIT";
                else
                    return insulationResistance_Normal.ToString("F0") + " kΩ\n✓ INSULATION OK";

            case "CommsSignal":
                if (SystemStateManager.Instance != null &&
                    SystemStateManager.Instance.IsCommsFault)
                    return commsReading_Fault;
                else
                    return commsReading_Normal;

            default:
                return "---";
        }
    }

    void OnDestroy()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged -= OnFaultChanged;
    }
}