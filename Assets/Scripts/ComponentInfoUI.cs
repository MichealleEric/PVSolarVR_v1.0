using UnityEngine;

using TMPro;

public class ComponentInfoUI : MonoBehaviour
{
    [Header("── UI References ────────────────")]
    public GameObject     tooltipCanvas;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI bodyText;

    [Header("── Ray Interactor ───────────────")]
    [Tooltip("Drag the RightHand Controller here")]
    public UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor rayInteractor;

    [Header("── Settings ─────────────────────")]
    [Tooltip("Tooltip floats this far in front of the hit point")]
    public float tooltipOffset = 0.3f;

    // ── Private ───────────────────────────────────────────
    private ComponentInfo _currentInfo;

    // ──────────────────────────────────────────────────────
    void Update()
    {
        if (rayInteractor == null) return;

        // Ask the ray interactor if it hit anything this frame
        if (rayInteractor.TryGetCurrentUIRaycastResult(
                out UnityEngine.EventSystems.RaycastResult uiHit))
        {
            // Hit a UI element — hide tooltip
            HideTooltip();
            return;
        }

        // Check for 3D object hit via physics raycast
        RaycastHit hit;
        Vector3 origin    = rayInteractor.transform.position;
        Vector3 direction = rayInteractor.transform.forward;

        if (Physics.Raycast(origin, direction, out hit, 10f))
        {
            ComponentInfo info = hit.collider
                .GetComponentInParent<ComponentInfo>();

            if (info != null)
            {
                // Pointing at a component — show tooltip
                ShowTooltip(info, hit.point, direction);
            }
            else
            {
                HideTooltip();
            }
        }
        else
        {
            HideTooltip();
        }
    }

    void ShowTooltip(ComponentInfo info, Vector3 hitPoint, Vector3 direction)
    {
        if (tooltipCanvas == null) return;

        tooltipCanvas.SetActive(true);

        // Position tooltip slightly in front of the hit surface
        tooltipCanvas.transform.position =
            hitPoint + (-direction * tooltipOffset);

        // Face the tooltip toward the player camera
        Transform cam = Camera.main.transform;
        tooltipCanvas.transform.LookAt(
            tooltipCanvas.transform.position + cam.rotation * Vector3.forward,
            cam.rotation * Vector3.up);

        // Fill text from ComponentInfo
        if (titleText != null)
            titleText.text = info.componentName;

        if (bodyText != null)
            bodyText.text = info.GetDescription();
    }

    void HideTooltip()
    {
        if (tooltipCanvas != null)
            tooltipCanvas.SetActive(false);
    }
}