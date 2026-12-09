using UnityEngine;
using TMPro;

public class StepInstructionUI : MonoBehaviour
{
    [Header("── Text Reference ───────────────")]
    public TextMeshProUGUI stepText;

    [Header("── Step Messages ────────────────")]
    // These match InstallationManager.InstallStep enum order exactly
    [TextArea(1,2)] public string msg_PlaceSolarPanels
        = "Step 1 — Place both solar panels onto the frame";
    [TextArea(1,2)] public string msg_MountChargeController
        = "Step 2 — Mount the charge controller on the wall";
    [TextArea(1,2)] public string msg_PlaceBatteryBank
        = "Step 3 — Place both batteries on the table";
    [TextArea(1,2)] public string msg_MountInverter
        = "Step 4 — Mount the inverter on the wall";
    [TextArea(1,2)] public string msg_PlaceLoadBox
        = "Step 5 — Place the load box in position";
    [TextArea(1,2)] public string msg_WirePanelsToController
        = "Step 6 — Connect DC cable from panels to charge controller";
    [TextArea(1,2)] public string msg_WireControllerToBattery
        = "Step 7 — Connect cable from charge controller to battery bank";
    [TextArea(1,2)] public string msg_SelectBatteryConfig
        = "Step 8 — Choose battery wiring: Series or Parallel";
    [TextArea(1,2)] public string msg_WireBatteryToInverter
        = "Step 9 — Connect cable from battery bank to inverter";
    [TextArea(1,2)] public string msg_WireInverterToLoad
        = "Step 10 — Connect AC cable from inverter to load box";
    [TextArea(1,2)] public string msg_Complete
        = "Installation complete! System powering up...";

    // ──────────────────────────────────────────────────────
    void Start()
    {
        // Subscribe — whenever step changes, UpdateDisplay is called
        if (InstallationManager.Instance != null)
            InstallationManager.Instance.OnStepChanged += UpdateDisplay;

        // Show the first step immediately
        UpdateDisplay(InstallationManager.InstallStep.PlaceSolarPanels);
    }

    void UpdateDisplay(InstallationManager.InstallStep step)
    {
        if (stepText == null) return;

        switch (step)
        {
            case InstallationManager.InstallStep.PlaceSolarPanels:
                stepText.text = msg_PlaceSolarPanels;        break;
            case InstallationManager.InstallStep.MountChargeController:
                stepText.text = msg_MountChargeController;   break;
            case InstallationManager.InstallStep.PlaceBatteryBank:
                stepText.text = msg_PlaceBatteryBank;        break;
            case InstallationManager.InstallStep.MountInverter:
                stepText.text = msg_MountInverter;           break;
            case InstallationManager.InstallStep.PlaceLoadBox:
                stepText.text = msg_PlaceLoadBox;            break;
            case InstallationManager.InstallStep.WirePanelsToController:
                stepText.text = msg_WirePanelsToController;  break;
            case InstallationManager.InstallStep.WireControllerToBattery:
                stepText.text = msg_WireControllerToBattery; break;
            case InstallationManager.InstallStep.SelectBatteryConfig:
                stepText.text = msg_SelectBatteryConfig;     break;
            case InstallationManager.InstallStep.WireBatteryToInverter:
                stepText.text = msg_WireBatteryToInverter;   break;
            case InstallationManager.InstallStep.WireInverterToLoad:
                stepText.text = msg_WireInverterToLoad;      break;
            case InstallationManager.InstallStep.Complete:
                stepText.text = msg_Complete;                break;
        }
    }

    void OnDestroy()
    {
        if (InstallationManager.Instance != null)
            InstallationManager.Instance.OnStepChanged -= UpdateDisplay;
    }
}