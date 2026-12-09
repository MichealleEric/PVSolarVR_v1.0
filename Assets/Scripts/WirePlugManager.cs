using UnityEngine;
using System.Collections.Generic;

public class WirePlugManager : MonoBehaviour
{
    // ── Each entry pairs a plug with the step that unlocks it ─
    [System.Serializable]
    public class PlugEntry
    {
        public GameObject plugObject;
        public InstallationManager.InstallStep activatesAtStep;
    }

    [Header("── Wire Plug Entries ───────────")]
    public List<PlugEntry> plugEntries = new List<PlugEntry>();

    // ──────────────────────────────────────────────────────
    void Start()
    {
        // All plugs start inactive — confirm they are off
        foreach (PlugEntry entry in plugEntries)
        {
            if (entry.plugObject != null)
                entry.plugObject.SetActive(false);
        }

        // Subscribe to step changes
        if (InstallationManager.Instance != null)
        {
            InstallationManager.Instance.OnStepChanged += OnStepChanged;

            // Check current step immediately
            // in case steps already advanced before this Start() ran
            OnStepChanged(InstallationManager.Instance.CurrentStep);
        }
        else
        {
            Debug.LogWarning("[WirePlugManager] " +
                "InstallationManager not found. " +
                "Activating all plugs as fallback.");

            // Fallback — activate all plugs if no manager exists
            // useful for testing Scene 1 in isolation
            foreach (PlugEntry entry in plugEntries)
                if (entry.plugObject != null)
                    entry.plugObject.SetActive(true);
        }
    }

    void OnStepChanged(InstallationManager.InstallStep currentStep)
    {
        foreach (PlugEntry entry in plugEntries)
        {
            if (entry.plugObject == null) continue;

            bool shouldBeActive = currentStep >= entry.activatesAtStep;

            // Only call SetActive when state actually changes
            // avoids unnecessary re-initialisation
            if (entry.plugObject.activeSelf != shouldBeActive)
            {
                entry.plugObject.SetActive(shouldBeActive);

                if (shouldBeActive)
                    Debug.Log("[WirePlugManager] Activated: "
                        + entry.plugObject.name
                        + " at step: " + currentStep);
            }
        }
    }

    void OnDestroy()
    {
        if (InstallationManager.Instance != null)
            InstallationManager.Instance.OnStepChanged -= OnStepChanged;
    }
}