using UnityEngine;
using TMPro;

public class PVSystemDashboard : MonoBehaviour
{
    [Header("── Parameter Text Fields ─────────")]
    public TextMeshProUGUI efficiencyText;
    public TextMeshProUGUI voltageText;
    public TextMeshProUGUI chargingStateText;
    public TextMeshProUGUI powerOutputText;
    public TextMeshProUGUI batterySOCText;
    public TextMeshProUGUI connectionModeText;
    public TextMeshProUGUI irradianceText;

    [Header("── Simulated Base Values ──────────")]
    public float panelEfficiency   = 18.5f;   // percent
    public float batteryVoltage    = 48.2f;   // volts
    public float batterySOC        = 78f;     // percent
    public float powerOutput       = 840f;    // watts
    public float solarIrradiance   = 850f;    // W/m²

    // ── Private ───────────────────────────────────────────
    private SystemStateManager.FaultState _currentFault
        = SystemStateManager.FaultState.Normal;

    private float _updateTimer = 0f;
    private const float UPDATE_INTERVAL = 1.5f; // refresh every 1.5 seconds

    // ──────────────────────────────────────────────────────
    void Start()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged += OnFaultChanged;

        RefreshDashboard();
    }

    void Update()
    {
        // Refresh dashboard at intervals — not every frame
        _updateTimer += Time.deltaTime;
        if (_updateTimer >= UPDATE_INTERVAL)
        {
            _updateTimer = 0f;
            RefreshDashboard();
        }
    }

    void OnFaultChanged(SystemStateManager.FaultState fault)
    {
        _currentFault = fault;
        RefreshDashboard();
    }

    void RefreshDashboard()
    {
        // Small fluctuation to make values feel live
        float flicker = Mathf.Sin(Time.time * 0.5f) * 0.1f;

        switch (_currentFault)
        {
            case SystemStateManager.FaultState.Normal:
                ShowNormalState(flicker);
                break;

            case SystemStateManager.FaultState.GroundFault:
                ShowGroundFaultState(flicker);
                break;

            case SystemStateManager.FaultState.CommsFault:
                ShowCommsFaultState(flicker);
                break;
        }

        // Connection mode always reflects user's wiring choice
        UpdateConnectionMode();
    }

    void ShowNormalState(float flicker)
    {
        SetParam(efficiencyText,
            $"Panel Efficiency:   {(panelEfficiency + flicker):F1} %",
            Color.green);

        SetParam(voltageText,
            $"Battery Voltage:    {(batteryVoltage + flicker * 0.3f):F1} V",
            Color.green);

        SetParam(chargingStateText,
            "Charging State:     ● CHARGING",
            Color.green);

        SetParam(powerOutputText,
            $"Power to Battery:   {(powerOutput + flicker * 5f):F0} W",
            Color.green);

        SetParam(batterySOCText,
            $"Battery SOC:        {batterySOC:F0} %",
            Color.green);

        SetParam(irradianceText,
            $"Solar Irradiance:   {(solarIrradiance + flicker * 10f):F0} W/m²",
            Color.white);
    }

    void ShowGroundFaultState(float flicker)
    {
        // Panels still generate but system is unsafe
        SetParam(efficiencyText,
            $"Panel Efficiency:   {(panelEfficiency + flicker):F1} %",
            Color.yellow);

        SetParam(voltageText,
            $"Battery Voltage:    {(batteryVoltage + flicker * 0.3f):F1} V",
            Color.yellow);

        SetParam(chargingStateText,
            "Charging State:     ⚠ UNSAFE — ISO FAULT",
            Color.red);

        SetParam(powerOutputText,
            $"Power to Battery:   {(powerOutput + flicker * 5f):F0} W  ⚠ Leakage",
            Color.red);

        SetParam(batterySOCText,
            $"Battery SOC:        {batterySOC:F0} %",
            Color.yellow);

        SetParam(irradianceText,
            $"Solar Irradiance:   {(solarIrradiance + flicker * 10f):F0} W/m²",
            Color.white);
    }

    void ShowCommsFaultState(float flicker)
    {
        // Panels and battery fine but charging is halted
        SetParam(efficiencyText,
            $"Panel Efficiency:   {(panelEfficiency + flicker):F1} %",
            Color.green);

        SetParam(voltageText,
            $"Battery Voltage:    {(batteryVoltage + flicker * 0.3f):F1} V  (last known)",
            new Color(1f, 0.5f, 0f));

        SetParam(chargingStateText,
            "Charging State:     ⚠ STOPPED — No BMS response",
            Color.red);

        SetParam(powerOutputText,
            "Power to Battery:   0 W  — Inverter halted charging",
            Color.red);

        SetParam(batterySOCText,
            "Battery SOC:        UNKNOWN — Comms lost",
            new Color(1f, 0.5f, 0f));

        SetParam(irradianceText,
            $"Solar Irradiance:   {(solarIrradiance + flicker * 10f):F0} W/m²",
            Color.white);
    }

    void UpdateConnectionMode()
    {
        if (connectionModeText == null) return;

        if (SystemStateManager.Instance == null)
        {
            connectionModeText.text  = "Connection Mode:    --";
            connectionModeText.color = Color.white;
            return;
        }

        bool isSeries =
            SystemStateManager.Instance.CurrentWiring ==
            SystemStateManager.WiringMode.Series;

        connectionModeText.text = isSeries
            ? "Connection Mode:    SERIES  (Higher Voltage)"
            : "Connection Mode:    PARALLEL  (Higher Current)";

        connectionModeText.color = Color.cyan;
    }

    // ── Helper ────────────────────────────────────────────
    void SetParam(TextMeshProUGUI field, string text, Color colour)
    {
        if (field == null) return;
        field.text  = text;
        field.color = colour;
    }

    void OnDestroy()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged -= OnFaultChanged;
    }
}