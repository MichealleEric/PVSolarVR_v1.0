using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WiringChoiceUI : MonoBehaviour
{
    [Header("── Canvas ───────────────────────")]
    public GameObject choiceCanvas;

    [Header("── Buttons ──────────────────────")]
    public Button seriesButton;
    public Button parallelButton;

    [Header("── Info Texts ───────────────────")]
    public TextMeshProUGUI seriesInfoText;
    public TextMeshProUGUI parallelInfoText;

    // ──────────────────────────────────────────────────────
    void Start()
    {
        // Hidden at start
        if (choiceCanvas != null)
            choiceCanvas.SetActive(false);

        // Subscribe to step changes
        if (InstallationManager.Instance != null)
            InstallationManager.Instance.OnStepChanged += OnStepChanged;

        // Wire button clicks
        if (seriesButton   != null) seriesButton.onClick
            .AddListener(OnSeriesChosen);
        if (parallelButton != null) parallelButton.onClick
            .AddListener(OnParallelChosen);

        // Set description texts
        if (seriesInfoText != null)
            seriesInfoText.text =
                "Series wiring: Voltages add up.\n" +
                "Both negatives connect to positives in chain.\n" +
                "Higher voltage, same current.";

        if (parallelInfoText != null)
            parallelInfoText.text =
                "Parallel wiring: Currents add up.\n" +
                "All positives connect together, all negatives together.\n" +
                "Same voltage, higher current capacity.";
    }

    void OnStepChanged(InstallationManager.InstallStep step)
    {
        // Only show this panel during the battery config step
        if (choiceCanvas != null)
            choiceCanvas.SetActive(
                step == InstallationManager.InstallStep.SelectBatteryConfig);
    }

    void OnSeriesChosen()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.SetWiring(
                SystemStateManager.WiringMode.Series);

        if (InstallationManager.Instance != null)
            InstallationManager.Instance.ReportBatteryConfigSelected();

        if (choiceCanvas != null)
            choiceCanvas.SetActive(false);

        Debug.Log("[WiringUI] Series configuration selected");
    }

    void OnParallelChosen()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.SetWiring(
                SystemStateManager.WiringMode.Parallel);

        if (InstallationManager.Instance != null)
            InstallationManager.Instance.ReportBatteryConfigSelected();

        if (choiceCanvas != null)
            choiceCanvas.SetActive(false);

        Debug.Log("[WiringUI] Parallel configuration selected");
    }

    void OnDestroy()
    {
        if (InstallationManager.Instance != null)
            InstallationManager.Instance.OnStepChanged -= OnStepChanged;
    }
}