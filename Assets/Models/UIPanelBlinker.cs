using UnityEngine;
using System.Collections;

/// <summary>
/// Makes a UI panel blink (fade in/out) by changing its CanvasGroup.alpha.
/// The GameObject itself stays active at all times.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class UIPanelBlinker : MonoBehaviour
{
    [Header("Target Panel (optional)")]
    [Tooltip("The UI panel to blink. If empty, this GameObject will be used.")]
    public GameObject targetPanel;

    [Header("Blink Timing")]
    [Tooltip("How long the panel stays fully visible (seconds).")]
    public float visibleDuration = 1f;
    [Tooltip("How long the panel stays invisible (alpha = 0) (seconds).")]
    public float invisibleDuration = 1f;
    [Tooltip("Delay before blinking starts (seconds).")]
    public float initialDelay = 0f;
    [Tooltip("If true, blinking starts automatically when the script is enabled.")]
    public bool startOnEnable = true;

    [Header("Raycast Settings")]
    [Tooltip("If true, the panel will block raycasts (clicks) even when invisible.")]
    public bool blockRaycastsWhenInvisible = false;

    private CanvasGroup canvasGroup;
    private Coroutine blinkCoroutine;

    private void Awake()
    {
        // Determine which GameObject to work with
        GameObject go = targetPanel != null ? targetPanel : gameObject;

        // Get or add CanvasGroup
        canvasGroup = go.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = go.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        if (startOnEnable)
            StartBlinking();
    }

    private void OnDisable()
    {
        StopBlinking();
        // Optionally reset alpha to visible when disabled
        if (canvasGroup != null)
            canvasGroup.alpha = 1f;
    }

    /// <summary>
    /// Starts the blinking loop.
    /// </summary>
    public void StartBlinking()
    {
        StopBlinking();
        blinkCoroutine = StartCoroutine(BlinkLoop());
    }

    /// <summary>
    /// Stops the blinking loop.
    /// </summary>
    public void StopBlinking()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }
    }

    private IEnumerator BlinkLoop()
    {
        if (initialDelay > 0f)
            yield return new WaitForSeconds(initialDelay);

        while (true)
        {
            // Become visible
            canvasGroup.alpha = 1f;
            // (Optional) manage raycasts when visible
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            yield return new WaitForSeconds(visibleDuration);

            // Become invisible (alpha 0)
            canvasGroup.alpha = 0f;
            // Control raycast blocking based on user preference
            if (!blockRaycastsWhenInvisible)
            {
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
            // If blockRaycastsWhenInvisible is true, raycasts remain enabled while invisible
            yield return new WaitForSeconds(invisibleDuration);
        }
    }
}