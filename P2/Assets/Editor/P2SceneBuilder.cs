using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.SceneManagement;

public static class P2SceneBuilder
{
    [MenuItem("Praktikum P2/1. Buat Scene P2 Tracking Diagnostics")]
    public static void BuildP2Scene()
    {
        var current = SceneManager.GetActiveScene();
        if (!current.IsValid() || current.rootCount == 0)
        {
            EditorUtility.DisplayDialog("Praktikum P2", "Buka scene P1 yang sudah berisi AR Session dan XR Origin terlebih dahulu.", "OK");
            return;
        }
        string path = "Assets/Scenes/P2_TrackingDiagnosticsScene.unity";
        if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
        if (!EditorSceneManager.SaveScene(current, path))
        {
            EditorUtility.DisplayDialog("Praktikum P2", "Scene P2 tidak berhasil disimpan.", "OK");
            return;
        }
        var scene = SceneManager.GetActiveScene();
        var cam = Object.FindObjectsOfType<Camera>().FirstOrDefault(c => c.CompareTag("MainCamera"));
        if (cam == null) cam = Object.FindObjectOfType<Camera>();
        if (Object.FindObjectOfType<ARSession>() == null || Object.FindObjectOfType<ARPlaneManager>() == null)
            Debug.LogWarning("P2: Pastikan scene memiliki AR Session dan AR Plane Manager seperti yang diminta modul.");

        var canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);

        var panelGO = new GameObject("DiagnosticPanel", typeof(RectTransform), typeof(Image));
        panelGO.transform.SetParent(canvasGO.transform, false);
        var panelRect = panelGO.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0, 1); panelRect.anchorMax = new Vector2(0, 1);
        panelRect.pivot = new Vector2(0, 1); panelRect.anchoredPosition = new Vector2(20, -20);
        panelRect.sizeDelta = new Vector2(800, 500);
        panelGO.GetComponent<Image>().color = new Color(0, 0, 0, 150f / 255f);

        var textGO = new GameObject("DiagnosticText", typeof(RectTransform), typeof(Text));
        textGO.transform.SetParent(panelGO.transform, false);
        var textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(16, 12); textRect.offsetMax = new Vector2(-16, -12);
        var uiText = textGO.GetComponent<Text>();
        uiText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        uiText.fontSize = 28; uiText.color = Color.white; uiText.alignment = TextAnchor.UpperLeft;
        uiText.resizeTextForBestFit = true; uiText.resizeTextMinSize = 14; uiText.resizeTextMaxSize = 28;
        uiText.text = "AR PIPELINE MONITOR (P2)\nMenunggu data tracking...";

        var monitor = canvasGO.AddComponent<ARPipelineMonitor>();
        monitor.diagnosticText = uiText;
        monitor.arCamera = cam;
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);

        var list = EditorBuildSettings.scenes.ToList();
        var entry = new EditorBuildSettingsScene(path, true);
        int idx = list.FindIndex(s => s.path == path);
        if (idx >= 0) list[idx] = entry; else list.Add(entry);
        EditorBuildSettings.scenes = list.ToArray();
        Selection.activeGameObject = canvasGO;
        EditorUtility.DisplayDialog("Praktikum P2", "Scene P2 dibuat. Periksa Canvas dan referensi kamera, lalu Build Settings: aktifkan hanya P2_TrackingDiagnosticsScene sebelum Build and Run.", "OK");
    }
}
