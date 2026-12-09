using UnityEngine;
using TMPro;

public class BatteryController : MonoBehaviour
{
    [Header("── Display References ──────────")]
    [Tooltip("Small text label on battery showing status")]
    public TextMeshProUGUI batteryStatusText;
    public Renderer        batteryLED;

    [Header("── LED Materials ───────────────")]
    public Material ledNormal;
    public Material ledFault;

    [Header("── Comms Cable Renderer ─────────")]
    [Tooltip("The RS-485 communication cable renderer")]
    public Renderer commsCableRenderer;
    public Material commsCableNormal;
    public Material commsCableFault;

    [Header("── Status Messages ──────────────")]
    public string msgNormal    = "BMS OK\nComms Active";
    public string msgCommsFault = "NO RESPONSE\nRS-485 OPEN CIRCUIT";
    public string msgGroundFault = "BMS OK\nMonitor DC lines";

    [Header("── DMM Readings ─────────────────")]
    public float batteryVoltage_Normal = 48.2f;
    public float batteryVoltage_Fault  = 48.2f; // voltage unchanged in comms fault
    public string commsLineReading_Normal = "Signal: 5V  Data: ACTIVE";
    public string commsLineReading_Fault  = "Signal: 0V  Data: NONE";

    // ──────────────────────────────────────────────────────
    void Start()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged += OnFaultChanged;

        UpdateState(SystemStateManager.FaultState.Normal);
    }

    void OnFaultChanged(SystemStateManager.FaultState fault)
    {
        UpdateState(fault);
    }

    void UpdateState(SystemStateManager.FaultState fault)
    {
        switch (fault)
        {
            case SystemStateManager.FaultState.Normal:
                SetStatus(msgNormal, Color.green);
                SetLED(ledNormal);
                SetCommsCable(commsCableNormal);
                break;

            case SystemStateManager.FaultState.CommsFault:
                SetStatus(msgCommsFault, Color.red);
                SetLED(ledFault);
                SetCommsCable(commsCableFault);
                break;

            case SystemStateManager.FaultState.GroundFault:
                SetStatus(msgGroundFault, Color.yellow);
                SetLED(ledNormal); // battery itself is fine
                SetCommsCable(commsCableNormal);
                break;
        }
    }

    void SetStatus(string message, Color colour)
    {
        if (batteryStatusText == null) return;
        batteryStatusText.text  = message;
        batteryStatusText.color = colour;
    }

    void SetLED(Material mat)
    {
        if (batteryLED == null || mat == null) return;
        batteryLED.material = mat;
    }

    void SetCommsCable(Material mat)
    {
        if (commsCableRenderer == null || mat == null) return;
        commsCableRenderer.material = mat;
    }

    // ── Called by DigitalMultimeter ───────────────────────
    public string GetDMMReading(string measurementType)
    {
        bool isCommsFault = SystemStateManager.Instance != null &&
                            SystemStateManager.Instance.IsCommsFault;
        switch (measurementType)
        {
            case "BatteryVoltage":
                float v = isCommsFault
                    ? batteryVoltage_Fault
                    : batteryVoltage_Normal;
                return v.ToString("F1") + " V DC";

            case "CommsLine":
                return isCommsFault
                    ? commsLineReading_Fault
                    : commsLineReading_Normal;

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