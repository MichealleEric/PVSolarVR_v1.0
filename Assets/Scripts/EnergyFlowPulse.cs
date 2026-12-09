using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class EnergyFlowPulse : MonoBehaviour
{
    [Header("── Colours ────────────────────────")]
    public Color normalColor      = new Color(1f, 0.55f, 0f);
    public Color groundFaultColor = new Color(1f, 0.05f, 0f);
    public Color commsFaultColor  = new Color(1f, 0.45f, 0f);

    [Header("── Pulse ──────────────────────────")]
    [Range(0.5f, 6f)] public float normalSpeed  = 1.8f;
    [Range(0.5f, 6f)] public float faultSpeed   = 6f;
    [Range(0f,   3f)] public float maxIntensity = 1.2f;

    [Header("── Cable Type ─────────────────────")]
    [Tooltip("Tick ON for the battery cable only")]
    public bool isBatteryCable = false;

    private Renderer _rend;
    private MaterialPropertyBlock _block;
    private bool _active = true;

    void Start()
    {
        _rend  = GetComponent<Renderer>();
        _block = new MaterialPropertyBlock();
        _rend.material.EnableKeyword("_EMISSION");

        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged += OnFaultChanged;
    }

    void Update()
    {
        if (!_active) { ApplyEmission(Color.black); return; }

        Color col   = ChooseColour();
        float speed = (SystemStateManager.Instance != null &&
                       SystemStateManager.Instance.IsGroundFault)
                       ? faultSpeed : normalSpeed;

        float pulse = (Mathf.Sin(Time.time * speed) + 1f) * 0.5f;
        ApplyEmission(col * (pulse * maxIntensity));
    }

    Color ChooseColour()
    {
        if (SystemStateManager.Instance == null) return normalColor;
        if (SystemStateManager.Instance.IsGroundFault) return groundFaultColor;
        if (SystemStateManager.Instance.IsCommsFault)  return commsFaultColor;
        return normalColor;
    }

    void ApplyEmission(Color c)
    {
        _rend.GetPropertyBlock(_block);
        _block.SetColor("_EmissionColor", c);
        _rend.SetPropertyBlock(_block);
    }

    void OnFaultChanged(SystemStateManager.FaultState fault)
    {
        if (isBatteryCable && fault == SystemStateManager.FaultState.CommsFault)
            _active = false;
        else
            _active = true;
    }

    void OnDestroy()
    {
        if (SystemStateManager.Instance != null)
            SystemStateManager.Instance.OnFaultChanged -= OnFaultChanged;
    }
}