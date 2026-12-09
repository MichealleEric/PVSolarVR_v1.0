using UnityEngine;


public class StepGatedObject : MonoBehaviour
{
    [Tooltip("Object activates only when this step is reached")]
    public InstallationManager.InstallStep activatesAtStep;

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable _grab;
    private Renderer[]         _renderers;
    private Collider[]         _colliders;

    void Start()
    {
        _grab      = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        _renderers = GetComponentsInChildren<Renderer>();
        _colliders = GetComponentsInChildren<Collider>();

        // Start fully hidden and disabled
        SetActive(false);

        if (InstallationManager.Instance != null)
        {
            InstallationManager.Instance.OnStepChanged += OnStepChanged;

            // Check immediately in case we already missed the event
            CheckStep(InstallationManager.Instance.CurrentStep);
        }
    }

    void OnStepChanged(InstallationManager.InstallStep step)
    {
        CheckStep(step);
    }

    void CheckStep(InstallationManager.InstallStep step)
    {
        bool shouldBeActive = step >= activatesAtStep;
        SetActive(shouldBeActive);
    }

    void SetActive(bool active)
    {
        // Show or hide all renderers (mesh visibility)
        foreach (Renderer r in _renderers)
            if (r != null) r.enabled = active;

        // Enable or disable all colliders
        foreach (Collider c in _colliders)
            if (c != null) c.enabled = active;

        // Enable or disable grab interaction
        if (_grab != null)
            _grab.enabled = active;

        if (active)
            Debug.Log("[StepGated] Activated: " + gameObject.name);
    }

    void OnDestroy()
    {
        if (InstallationManager.Instance != null)
            InstallationManager.Instance.OnStepChanged -= OnStepChanged;
    }
}