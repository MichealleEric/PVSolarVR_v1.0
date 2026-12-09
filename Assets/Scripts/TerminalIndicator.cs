using UnityEngine;

public class TerminalIndicator : MonoBehaviour
{
    [Header("── Materials ───────────────────")]
    public Material matUnconnected;
    public Material matConnected;
    public Material matActive;

    [Header("── Active At Step ───────────────")]
    public InstallationManager.InstallStep activeAtStep;

    [Header("── Pulse Speed ──────────────────")]
    [Range(0.5f, 4f)]
    public float pulseSpeed = 2.5f;

    // ── Private ───────────────────────────────────────────
    private Renderer _rend;
    private bool     _isConnected = false;
    private bool     _isActive    = false;
    private float    _pulseTimer  = 0f;
    private bool     _pulseState  = false;

    // ──────────────────────────────────────────────────────
    void Start()
    {
        _rend = GetComponent<Renderer>();
        SetMaterial(matUnconnected);

        if (InstallationManager.Instance != null)
            InstallationManager.Instance.OnStepChanged
                += OnStepChanged;
    }

    void Update()
    {
        if (!_isActive || _isConnected) return;

        _pulseTimer += Time.deltaTime;

        if (_pulseTimer >= 1f / pulseSpeed)
        {
            _pulseTimer = 0f;
            _pulseState = !_pulseState;

            if (_rend != null)
            {
                Color emission = _pulseState
                    ? new Color(2f, 0.8f, 0f)
                    : new Color(0.2f, 0.1f, 0f);

                _rend.material.SetColor(
                    "_EmissionColor", emission);
            }
        }
    }

    void OnStepChanged(InstallationManager.InstallStep step)
    {
        if (_isConnected) return;

        _isActive = (step == activeAtStep);

        SetMaterial(_isActive ? matActive : matUnconnected);
    }

    public void MarkConnected()
    {
        _isConnected = true;
        _isActive    = false;
        SetMaterial(matConnected);

        if (_rend != null)
            _rend.material.SetColor(
                "_EmissionColor",
                new Color(0f, 2f, 0.4f));
    }

    void SetMaterial(Material mat)
    {
        if (_rend == null || mat == null) return;
        _rend.material = mat;
    }

    void OnDestroy()
    {
        if (InstallationManager.Instance != null)
            InstallationManager.Instance.OnStepChanged
                -= OnStepChanged;
    }
}