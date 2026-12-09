using UnityEngine;
using TMPro;


public class DigitalMultimeter : MonoBehaviour
{
    [Header("── Display ──────────────────────")]
    public TextMeshProUGUI readingText;

    [Header("── Probe Tip ────────────────────")]
    [Tooltip("The trigger collider at the probe tip")]
    public Transform probeTip;

    [Header("── Measurement Mode ─────────────")]
    [Tooltip("What the DMM is currently set to measure")]
    public MeasureMode currentMode = MeasureMode.Voltage;

    public enum MeasureMode
    {
        Voltage,
        Resistance,
        CommsSignal
    }

    // ── Private ───────────────────────────────────────────
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable _grab;
    private string _lastReading = "- - - -";

    // ──────────────────────────────────────────────────────
    void Awake()
    {
        _grab = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        UpdateDisplay("- - - -");
    }

    // ── Probe contact detection ───────────────────────────
    // Fires when probe tip trigger overlaps a collider
    void OnTriggerEnter(Collider other)
    {
        // Check if touching an InverterController measurement point
        InverterController inverter =
            other.GetComponentInParent<InverterController>();
        if (inverter != null)
        {
            string reading = GetInverterReading(inverter);
            UpdateDisplay(reading);
            return;
        }

        // Check if touching a BatteryController measurement point
        BatteryController battery =
            other.GetComponentInParent<BatteryController>();
        if (battery != null)
        {
            string reading = GetBatteryReading(battery);
            UpdateDisplay(reading);
            return;
        }

        // Check if touching a Terminal
        Terminal terminal = other.GetComponent<Terminal>();
        if (terminal != null)
        {
            UpdateDisplay(MeasureTerminal(terminal));
            return;
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Return to standby when probe lifts off
        UpdateDisplay("- - - -");
    }

    // ── Reading logic per mode ────────────────────────────
    string GetInverterReading(InverterController inverter)
    {
        switch (currentMode)
        {
            case MeasureMode.Resistance:
                return inverter.GetDMMReading("InsulationResistance");
            case MeasureMode.CommsSignal:
                return inverter.GetDMMReading("CommsSignal");
            default:
                // Voltage at inverter DC input
                return SystemStateManager.Instance != null &&
                       SystemStateManager.Instance.IsGroundFault
                       ? "DC: 47.8 V\n⚠ Ground leak detected"
                       : "DC: 48.2 V\n✓ Normal";
        }
    }

    string GetBatteryReading(BatteryController battery)
    {
        switch (currentMode)
        {
            case MeasureMode.CommsSignal:
                return battery.GetDMMReading("CommsLine");
            default:
                return battery.GetDMMReading("BatteryVoltage");
        }
    }

    string MeasureTerminal(Terminal terminal)
    {
        if (!terminal.IsConnected)
            return "No connection\n- - - -";

        return currentMode == MeasureMode.Voltage
            ? "Terminal: ~48V"
            : "Terminal: Connected";
    }

    // ── Cycle measurement mode ────────────────────────────
    // Call this from a button or controller input
    public void CycleMode()
    {
        int next = ((int)currentMode + 1) %
                   System.Enum.GetValues(typeof(MeasureMode)).Length;
        currentMode = (MeasureMode)next;
        UpdateDisplay("Mode: " + currentMode.ToString());
        Debug.Log("[DMM] Mode → " + currentMode);
    }

    void UpdateDisplay(string text)
    {
        _lastReading = text;
        if (readingText != null)
            readingText.text = text;
    }
}