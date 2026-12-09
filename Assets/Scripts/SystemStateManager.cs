using UnityEngine;

public class SystemStateManager : MonoBehaviour
{
    public static SystemStateManager Instance { get; private set; }

    public enum FaultState  { Normal, GroundFault, CommsFault }
    public enum WiringMode  { Series, Parallel }

    public FaultState CurrentFault  { get; private set; } = FaultState.Normal;
    public WiringMode CurrentWiring { get; private set; } = WiringMode.Series;

    public System.Action<FaultState> OnFaultChanged;
    public System.Action<WiringMode> OnWiringChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetFault(FaultState newFault)
    {
        CurrentFault = newFault;
        OnFaultChanged?.Invoke(newFault);
        Debug.Log("[SystemState] Fault → " + newFault);
    }

    public void SetWiring(WiringMode newMode)
    {
        CurrentWiring = newMode;
        OnWiringChanged?.Invoke(newMode);
        Debug.Log("[SystemState] Wiring → " + newMode);
    }

    public void ResetToNormal() => SetFault(FaultState.Normal);

    public bool IsNormal      => CurrentFault == FaultState.Normal;
    public bool IsGroundFault => CurrentFault == FaultState.GroundFault;
    public bool IsCommsFault  => CurrentFault == FaultState.CommsFault;
}