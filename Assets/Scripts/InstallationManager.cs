using UnityEngine;
using UnityEngine.SceneManagement;

public class InstallationManager : MonoBehaviour
{
    [Header("── Wire Plug Objects ─────────────")]
[Tooltip("Drag WireBase_DC here")]
public GameObject wirePlug_DC;

[Tooltip("Drag WireBase_Charge here")]
public GameObject wirePlug_Charge;

[Tooltip("Drag WireBase_Discharge here")]
public GameObject wirePlug_Discharge;

[Tooltip("Drag WireBase_AC here")]
public GameObject wirePlug_AC;

[Tooltip("Drag WireBase_Series here")]
public GameObject wirePlug_Series;

[Tooltip("Drag WireBase_Parallel here")]
public GameObject wirePlug_Parallel;
    // ── Singleton ─────────────────────────────────────────
    public static InstallationManager Instance { get; private set; }

    // ── Installation Steps in Order ───────────────────────
    public enum InstallStep
    {
        PlaceSolarPanels,       // Step 1
        MountChargeController,  // Step 2
        PlaceBatteryBank,       // Step 3
        MountInverter,          // Step 4
        PlaceLoadBox,           // Step 5
        WirePanelsToController, // Step 6
        WireControllerToBattery,// Step 7
        SelectBatteryConfig,    // Step 8 - series or parallel choice
        WireBatteryToInverter,  // Step 9
        WireInverterToLoad,     // Step 10
        Complete                // Done - triggers scene load
    }

    // ── Current Step ──────────────────────────────────────
    public InstallStep CurrentStep { get; private set; }
        = InstallStep.PlaceSolarPanels;

    // ── Events ─────────────────────────────────────────────
    // StepInstructionUI subscribes to OnStepChanged to update
    // the instruction text shown to the user
    public System.Action<InstallStep> OnStepChanged;
    public System.Action             OnInstallationComplete;

    // ── Counters ───────────────────────────────────────────
    // Two panels and two batteries must each be placed
    // before the step advances
    private int _panelsPlaced    = 0;
    private int _batteriesPlaced = 0;

    // ──────────────────────────────────────────────────────
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // ── Called by SnapMount when a component snaps ────────
    public void ReportSnapped(string componentTag)
    {
        switch (componentTag)
        {
            case "SolarPanel":
                _panelsPlaced++;
                Debug.Log("[Install] Panels placed: " + _panelsPlaced);
                // Both panels must be placed before advancing
                if (_panelsPlaced >= 1)
                    AdvanceTo(InstallStep.MountChargeController);
                break;

            case "ChargeController":
                AdvanceTo(InstallStep.PlaceBatteryBank);
                break;

            case "Battery":
                _batteriesPlaced++;
                Debug.Log("[Install] Batteries placed: " + _batteriesPlaced);
                if (_batteriesPlaced >= 2)
                    AdvanceTo(InstallStep.MountInverter);
                break;

            case "Inverter":
                AdvanceTo(InstallStep.PlaceLoadBox);
                break;

            case "LoadBox":
                AdvanceTo(InstallStep.WirePanelsToController);
                break;
        }
    }

    // ── Called by CableEnd when a cable is connected ──────
    public void ReportCableConnected(string cableType)
    {
        switch (cableType)
        {
            case "PV_To_Controller":
                AdvanceTo(InstallStep.WireControllerToBattery);
                break;

            case "Controller_To_Battery":
                AdvanceTo(InstallStep.SelectBatteryConfig);
                break;

            case "Battery_To_Inverter":
                AdvanceTo(InstallStep.WireInverterToLoad);
                break;

            case "Inverter_To_Load":
                AdvanceTo(InstallStep.Complete);
                break;
        }
    }

    // ── Called by WiringChoiceUI when user picks series or parallel
    public void ReportBatteryConfigSelected()
    {
        AdvanceTo(InstallStep.WireBatteryToInverter);
    }

    // ── Core advance logic ────────────────────────────────
   void AdvanceTo(InstallStep next)
{
    CurrentStep = next;
    OnStepChanged?.Invoke(next);
    Debug.Log("[InstallationManager] ── Step: " + next);

    // ── Activate wire plugs directly ──────────────────────
    // No events, no timing issues — direct reference call
    switch (next)
    {
        case InstallStep.WirePanelsToController:
            if (wirePlug_DC != null)
                wirePlug_DC.SetActive(true);
            break;

        case InstallStep.WireControllerToBattery:
            if (wirePlug_Charge != null)
                wirePlug_Charge.SetActive(true);
            break;

        case InstallStep.SelectBatteryConfig:
            if (wirePlug_Series != null)
                wirePlug_Series.SetActive(true);
            if (wirePlug_Parallel != null)
                wirePlug_Parallel.SetActive(true);
            break;

        case InstallStep.WireBatteryToInverter:
            if (wirePlug_Discharge != null)
                wirePlug_Discharge.SetActive(true);
            break;

        case InstallStep.WireInverterToLoad:
            if (wirePlug_AC != null)
                wirePlug_AC.SetActive(true);
            break;

        case InstallStep.Complete:
            OnInstallationComplete?.Invoke();
            Invoke(nameof(LoadFaultScene), 3f);
            break;
    }
}

    void LoadFaultScene()
    {
        SceneManager.LoadScene("Scene_FaultSimulation");
    }

    // ── Helper checks used by other scripts ───────────────
    public bool IsCurrentStep(InstallStep step)
        => CurrentStep == step;

    // Returns true if we are at or past a given step
    public bool HasReached(InstallStep step)
        => CurrentStep >= step;
}