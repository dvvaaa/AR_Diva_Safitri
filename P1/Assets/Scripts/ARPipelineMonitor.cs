using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class ARPipelineMonitor : MonoBehaviour
{
    [Header("Referensi Komponen UI")]
    public Text diagnosticText;

    [Header("Referensi Sistem AR")]
    public Camera arCamera;

    private ARSession _arSession;
    private ARPlaneManager _planeManager;
    private float _deltaTime = 0.0f;
    private readonly StringBuilder _infoBuilder = new StringBuilder();

    void Awake()
    {
        _arSession = FindObjectOfType<ARSession>();
        _planeManager = FindObjectOfType<ARPlaneManager>();
        if (arCamera == null) arCamera = Camera.main;
    }

    void Update()
    {
        _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
        float fps = _deltaTime > 0f ? 1.0f / _deltaTime : 0f;
        string trackingState = ARSession.state.ToString();
        string notTrackingReason = ARSession.notTrackingReason.ToString();
        Vector3 camPos = arCamera != null ? arCamera.transform.position : Vector3.zero;
        Vector3 camRot = arCamera != null ? arCamera.transform.eulerAngles : Vector3.zero;
        int planeCount = _planeManager != null ? _planeManager.trackables.count : 0;

        _infoBuilder.Clear();
        _infoBuilder.AppendLine("=== AR PIPELINE MONITOR (P2) ===");
        _infoBuilder.AppendLine($"Frame Rate (FPS) : {fps:F1} FPS");
        _infoBuilder.AppendLine($"Tracking State   : {trackingState}");
        _infoBuilder.AppendLine($"Failure Reason   : {notTrackingReason}");
        _infoBuilder.AppendLine("--------------------------------");
        _infoBuilder.AppendLine($"Posisi X, Y, Z   : ({camPos.x:F2}, {camPos.y:F2}, {camPos.z:F2}) meter");
        _infoBuilder.AppendLine($"Rotasi (Yaw/Deg) : {camRot.y:F1}°");
        _infoBuilder.AppendLine($"Bidang Terdeteksi: {planeCount} bidang");
        if (fps < 30.0f) _infoBuilder.AppendLine("[PERINGATAN]: FPS Rendah! Beban GPU tinggi.");
        if (notTrackingReason == "InsufficientFeatures") _infoBuilder.AppendLine("[MITIGASI]: Arahkan kamera ke area bertekstur!");
        else if (notTrackingReason == "ExcessiveMotion") _infoBuilder.AppendLine("[MITIGASI]: Gerakan terlalu cepat, perlambat!");
        if (diagnosticText != null) diagnosticText.text = _infoBuilder.ToString();
    }
}
