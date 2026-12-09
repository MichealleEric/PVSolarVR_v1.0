using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FaultSimulationUI : MonoBehaviour
{
    [Header("── Fault Buttons ────────────────")]
    public Button groundFaultButton;
    public Button commsFaultButton;
    public Button resetButton;

    [Header("── Status Display ───────────────")]
    public TextMeshProUGUI faultStatusText;
    public TextMeshProUGUI instructionText;

    [Header("── Instruction Messages ──────────")]
    [TextArea(2,3)]
    public string instruction_Normal =
        "System is running normally.\nSelect a fault to simulate.";

    [TextArea(2,3)]
    public string instruction_GroundFault =
        "⚠ GROUND FAULT ACTIVE\n" +
        "Use the DMM in Resistance mode.\n" +
        "Touch probe to DC- terminal and inverter chassis.\n" +
        "Reading below 100kΩ confirms fault.";

    [TextArea(2,3)]
    public string instruction_CommsFault =
        "⚠ COMMS FAULT ACTIVE\n" +
        "Check inverter display for BMS error.\n" +
        "Use DMM in Signal mode on RS-485 cable.\n" +
        "No signal confirms communication break.";

    // ──────────────────────────────────────────────────────
    void Start()
    {
        // Wire buttons
        if (groundFaultButton != null)
            groundFaultButton.onClick.AddListener(TriggerGroundFault);
        if (commsFaultButton != null)
            commsFaultButton.onClick.AddListener(TriggerCommsFault);
        if (resetButton != null)
            resetButton.onClick.AddListener(ResetSystem);

        // Subscribe to state changes
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged += OnFaultChanged;

        UpdateUI(SystemStateManager.FaultState.Normal);
    }

    void TriggerGroundFault()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.SetFault(
                SystemStateManager.FaultState.GroundFault);
    }

    void TriggerCommsFault()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.SetFault(
                SystemStateManager.FaultState.CommsFault);
    }

    void ResetSystem()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.ResetToNormal();
    }

    void OnFaultChanged(SystemStateManager.FaultState fault)
    {
        UpdateUI(fault);
    }

    void UpdateUI(SystemStateManager.FaultState fault)
    {
        switch (fault)
        {
            case SystemStateManager.FaultState.Normal:
                if (faultStatusText != null)
                {
                    faultStatusText.text  = "● NORMAL OPERATION";
                    faultStatusText.color = Color.green;
                }
                if (instructionText != null)
                    instructionText.text = instruction_Normal;
                break;

            case SystemStateManager.FaultState.GroundFault:
                if (faultStatusText != null)
                {
                    faultStatusText.text  = "⚠ GROUND FAULT";
                    faultStatusText.color = Color.red;
                }
                if (instructionText != null)
                    instructionText.text = instruction_GroundFault;
                break;

            case SystemStateManager.FaultState.CommsFault:
                if (faultStatusText != null)
                {
                    faultStatusText.text  = "⚠ COMMS FAILURE";
                    faultStatusText.color = new Color(1f, 0.5f, 0f);
                }
                if (instructionText != null)
                    instructionText.text = instruction_CommsFault;
                break;
        }
    }

    void OnDestroy()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged -= OnFaultChanged;
    }
}