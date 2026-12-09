using UnityEngine;

public class ComponentInfo : MonoBehaviour
{
    [Header("── Identity ──────────────────────")]
    public string componentName = "Enter component name";

    [TextArea(2, 3)]
    public string componentRole = "Describe what this component does.";

    [Header("── Fault Descriptions ───────────")]
    [TextArea(2, 3)]
    public string groundFaultDescription = "Describe ground fault effect here.";

    [TextArea(2, 3)]
    public string commsFaultDescription = "Describe comms fault effect here.";

    public string GetDescription()
    {
        if (SystemStateManager.Instance == null)
            return componentRole;

        switch (SystemStateManager.Instance.CurrentFault)
        {
            case SystemStateManager.FaultState.GroundFault:
                return groundFaultDescription;
            case SystemStateManager.FaultState.CommsFault:
                return commsFaultDescription;
            default:
                return componentRole;
        }
    }

    public string GetFaultLabel()
    {
        if (SystemStateManager.Instance == null) return "Normal";
        return SystemStateManager.Instance.CurrentFault.ToString();
    }
}