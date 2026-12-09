using UnityEngine;
using System.Collections;

/// <summary>
/// Toggles a UI panel (or any GameObject) active/inactive in a continuous loop.
/// </summary>
public class UIPanelToggler : MonoBehaviour
{
    [Header("Target Panel")]
    [Tooltip("The UI panel (GameObject) to toggle active/inactive.")]
    public GameObject targetPanel;

    [Header("Timing Settings")]
    [Tooltip("How long the panel stays active (seconds).")]
    public float activeDuration = 2f;
    [Tooltip("How long the panel stays inactive (seconds).")]
    public float inactiveDuration = 1f;
    [Tooltip("Delay before starting the first toggle loop (seconds).")]
    public float initialDelay = 0f;
    [Tooltip("If true, the loop starts automatically when the script is enabled.")]
    public bool startOnEnable = true;

    private Coroutine toggleCoroutine;

    private void OnEnable()
    {
        if (startOnEnable)
            StartLoop();
    }

    private void OnDisable()
    {
        StopLoop();
    }

    /// <summary>
    /// Starts the active/inactive toggle loop.
    /// </summary>
    public void StartLoop()
    {
        StopLoop(); // Ensure no duplicate coroutines
        toggleCoroutine = StartCoroutine(ToggleLoop());
    }

    /// <summary>
    /// Stops the toggle loop.
    /// </summary>
    public void StopLoop()
    {
        if (toggleCoroutine != null)
        {
            StopCoroutine(toggleCoroutine);
            toggleCoroutine = null;
        }
    }

    private IEnumerator ToggleLoop()
    {
        // Wait for the initial delay if specified
        if (initialDelay > 0f)
            yield return new WaitForSeconds(initialDelay);

        // Loop forever
        while (true)
        {
            // Activate panel
            if (targetPanel != null)
                targetPanel.SetActive(true);
            yield return new WaitForSeconds(activeDuration);

            // Deactivate panel
            if (targetPanel != null)
                targetPanel.SetActive(false);
            yield return new WaitForSeconds(inactiveDuration);
        }
    }
}