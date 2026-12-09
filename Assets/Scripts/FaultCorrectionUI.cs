using UnityEngine;
using TMPro;

public class FaultCorrectionUI : MonoBehaviour
{
    [Header("── Canvas ───────────────────────")]
    public GameObject correctionCanvas;

    [Header("── Text References ──────────────")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI stepsText;

    // ──────────────────────────────────────────────────────
    void Start()
    {
        // Hidden at start — only appears when fault is active
        if (correctionCanvas != null)
            correctionCanvas.SetActive(false);

        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged += OnFaultChanged;
    }

    void OnFaultChanged(SystemStateManager.FaultState fault)
    {
        if (correctionCanvas == null) return;

        // Hide panel during normal operation
        if (fault == SystemStateManager.FaultState.Normal)
        {
            correctionCanvas.SetActive(false);
            return;
        }

        // Show panel with correct fault content
        correctionCanvas.SetActive(true);

        switch (fault)
        {
            case SystemStateManager.FaultState.GroundFault:
                ShowGroundFaultCorrection();
                break;

            case SystemStateManager.FaultState.CommsFault:
                ShowCommsFaultCorrection();
                break;
        }
    }

    void ShowGroundFaultCorrection()
    {
        if (titleText != null)
        {
            titleText.text  = "⚠  GROUND FAULT — HOW TO FIX";
            titleText.color = Color.red;
        }

        if (stepsText != null)
        {
            stepsText.text =
                "<b>CAUSE:</b>\n" +
                "Insulation breakdown between a DC conductor " +
                "and the inverter chassis or earth.\n\n" +

                "<b>CORRECTION STEPS:</b>\n\n" +
                "① Isolate the PV array immediately.\n" +
                "   Switch off the DC isolator.\n\n" +
                "② Use DMM in Resistance mode.\n" +
                "   Measure between DC- and chassis.\n" +
                "   Healthy reading: > 1000 kΩ\n" +
                "   Fault reading: < 100 kΩ\n\n" +
                "③ Inspect all DC cable runs.\n" +
                "   Look for pinched, chafed or burnt insulation.\n\n" +
                "④ Check panel junction boxes.\n" +
                "   Water ingress causes insulation failure.\n\n" +
                "⑤ Replace damaged cable section.\n" +
                "   Retest insulation resistance before restart.\n\n" +
                "⑥ Reset inverter and confirm ISO FAULT is cleared.";
        }
    }

    void ShowCommsFaultCorrection()
    {
        if (titleText != null)
        {
            titleText.text  = "⚠  COMMS FAULT — HOW TO FIX";
            titleText.color = new Color(1f, 0.5f, 0f);
        }

        if (stepsText != null)
        {
            stepsText.text =
                "<b>CAUSE:</b>\n" +
                "RS-485 communication line between inverter " +
                "and battery BMS is open, short, or misconfigured.\n\n" +

                "<b>CORRECTION STEPS:</b>\n\n" +
                "① Check the RS-485 cable at both ends.\n" +
                "   Ensure connectors are fully seated.\n\n" +
                "② Use DMM in Signal mode on the comms cable.\n" +
                "   Healthy: 5V signal, data active.\n" +
                "   Fault: 0V, no data.\n\n" +
                "③ Verify cable polarity.\n" +
                "   RS-485 has A (+) and B (-) lines.\n" +
                "   Swapped polarity prevents communication.\n\n" +
                "④ Confirm baud rate settings match.\n" +
                "   Inverter and battery must use same rate.\n" +
                "   Common default: 9600 baud.\n\n" +
                "⑤ Restart the battery BMS first,\n" +
                "   then restart the inverter.\n\n" +
                "⑥ Confirm inverter shows BMS OK\n" +
                "   and resumes normal charging.";
        }
    }

    void OnDestroy()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged -= OnFaultChanged;
    }
}