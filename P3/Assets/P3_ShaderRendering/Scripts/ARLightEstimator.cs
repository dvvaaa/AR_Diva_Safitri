using UnityEngine;
using UnityEngine.XR.ARFoundation;

/// <summary>
/// Menyesuaikan Directional Light berdasarkan estimasi cahaya dari AR Camera.
/// Pasang pada GameObject Directional Light.
/// </summary>
[RequireComponent(typeof(Light))]
public class ARLightEstimator : MonoBehaviour
{
    [Header("Referensi AR Camera Manager")]
    [Tooltip("Tarik komponen AR Camera Manager dari Main Camera di bawah XR Origin ke kolom ini.")]
    public ARCameraManager arCameraManager;

    private Light directionalLight;

    private void Awake()
    {
        directionalLight = GetComponent<Light>();
    }

    private void OnEnable()
    {
        if (arCameraManager != null)
            arCameraManager.frameReceived += OnCameraFrameReceived;
    }

    private void OnDisable()
    {
        if (arCameraManager != null)
            arCameraManager.frameReceived -= OnCameraFrameReceived;
    }

    private void OnCameraFrameReceived(ARCameraFrameEventArgs args)
    {
        if (directionalLight == null)
            return;

        var lightEstimation = args.lightEstimation;

        if (lightEstimation.averageBrightness.HasValue)
            directionalLight.intensity = Mathf.Clamp(lightEstimation.averageBrightness.Value, 0f, 8f);

        if (lightEstimation.averageColorTemperature.HasValue)
        {
            directionalLight.colorTemperature = lightEstimation.averageColorTemperature.Value;
            directionalLight.useColorTemperature = true;
        }

        if (lightEstimation.colorCorrection.HasValue)
            directionalLight.color = lightEstimation.colorCorrection.Value;
    }

    /// <summary>Memasang ulang event jika referensi AR Camera Manager diubah saat runtime.</summary>
    public void SetCameraManager(ARCameraManager manager)
    {
        if (arCameraManager != null)
            arCameraManager.frameReceived -= OnCameraFrameReceived;

        arCameraManager = manager;

        if (isActiveAndEnabled && arCameraManager != null)
            arCameraManager.frameReceived += OnCameraFrameReceived;
    }
}
