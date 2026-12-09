using UnityEngine;
using System.Collections.Generic;

public class CurrentFlowAnimator : MonoBehaviour
{
    [Header("── Sphere Prefab ─────────────────")]
    public GameObject spherePrefab;

    [Header("── Settings ─────────────────────")]
    [Range(2, 8)]
    public int sphereCount = 4;

    [Range(0.1f, 3f)]
    public float flowSpeed = 1.2f;

    // ── Private ───────────────────────────────────────────
    private List<GameObject> _spheres = new List<GameObject>();
    private Vector3 _startPoint;
    private Vector3 _endPoint;
    private bool _isFlowing = false;
    private float _lineLength;

    // ──────────────────────────────────────────────────────
    void Start()
    {
        // Spheres hidden until wire is connected
        gameObject.SetActive(false);
    }

    // Called by WirePlug when connection is made
    public void StartFlow(Vector3 from, Vector3 to)
    {
        _startPoint = from;
        _endPoint   = to;
        _lineLength = Vector3.Distance(from, to);
        _isFlowing  = true;

        gameObject.SetActive(true);
        SpawnSpheres();
    }

    void SpawnSpheres()
    {
        // Clear any existing spheres
        foreach (var s in _spheres)
            if (s != null) Destroy(s);
        _spheres.Clear();

        if (spherePrefab == null) return;

        // Spawn spheres evenly spaced along the wire
        for (int i = 0; i < sphereCount; i++)
        {
            GameObject sphere = Instantiate(
                spherePrefab,
                _startPoint,
                Quaternion.identity,
                transform);

            _spheres.Add(sphere);
        }
    }

    void Update()
    {
        if (!_isFlowing || _spheres.Count == 0) return;

        float spacing = 1f / sphereCount;

        for (int i = 0; i < _spheres.Count; i++)
        {
            if (_spheres[i] == null) continue;

            // Each sphere offset along the wire
            float offset = (i * spacing);

            // t moves from 0 to 1 continuously
            float t = Mathf.Repeat(
                (Time.time * flowSpeed / _lineLength) + offset,
                1f);

            // Position along the wire
            _spheres[i].transform.position =
                Vector3.Lerp(_startPoint, _endPoint, t);
        }
    }

    // Call this when fault state changes
    public void SetFaultMode(bool isFault)
    {
        flowSpeed = isFault ? 0.3f : 1.2f;

        foreach (var s in _spheres)
        {
            if (s == null) continue;
            var rend = s.GetComponent<Renderer>();
            if (rend == null) continue;

            rend.material.SetColor("_EmissionColor",
                isFault
                ? new Color(2f, 0.1f, 0f)   // red fault glow
                : new Color(2f, 1.2f, 0f));  // normal yellow glow
        }
    }

    public void StopFlow()
    {
        _isFlowing = false;
        foreach (var s in _spheres)
            if (s != null) s.SetActive(false);
    }
}