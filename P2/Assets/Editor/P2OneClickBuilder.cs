using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;

public static class P2OneClickBuilder
{
    [MenuItem("AR P2/BUAT SCENE P2 SIAP BUILD (KLIK SEKALI)")]
    public static void CreateReadyP2()
    {
        // Reuse the supplied P1 scene generator so the AR Session, XR Origin,
        // camera, plane manager, raycast manager, and cube prefab are configured.
        ARProjectSetup.CreateScene();

        var camera = Object.FindObjectsOfType<Camera>()
            .FirstOrDefault(c => c.CompareTag("MainCamera"));
        var session = Object.FindObjectOfType<ARSession>();
        var planeManager = Object.FindObjectOfType<ARPlaneManager>();

        if (camera == null || session == null || planeManager == null)
        {
            EditorUtility.DisplayDialog("AR P2",
                "Komponen AR belum lengkap. Pastikan Packages selesai diunduh, lalu coba lagi.",
                "OK");
            return;
        }

        // Avoid duplicate HUD if the menu is clicked more than once.
        var oldCanvas = GameObject.Find("P2_DiagnosticCanvas");
        if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);

        var canvasGO = new GameObject("P2_DiagnosticCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.layer = LayerMask.NameToLayer("UI");
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        var panelGO = new GameObject("DiagnosticPanel", typeof(RectTransform), typeof(Image));
        panelGO.transform.SetParent(canvasGO.transform, false);
        var panelRect = panelGO.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0, 1);
        panelRect.anchorMax = new Vector2(0, 1);
        panelRect.pivot = new Vector2(0, 1);
        panelRect.anchoredPosition = new Vector2(20, -20);
        panelRect.sizeDelta = new Vector2(1000, 560);
        panelGO.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.68f);

        var textGO = new GameObject("DiagnosticText", typeof(RectTransform), typeof(Text));
        textGO.transform.SetParent(panelGO.transform, false);
        var textRect = textGO.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(24, 20);
        textRect.offsetMax = new Vector2(-24, -20);

        var uiText = textGO.GetComponent<Text>();
        uiText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        uiText.fontSize = 30;
        uiText.color = Color.white;
        uiText.alignment = TextAnchor.UpperLeft;
        uiText.horizontalOverflow = HorizontalWrapMode.Wrap;
        uiText.verticalOverflow = VerticalWrapMode.Overflow;
        uiText.resizeTextForBestFit = true;
        uiText.resizeTextMinSize = 18;
        uiText.resizeTextMaxSize = 30;
        uiText.text = "AR PIPELINE MONITOR (P2)\nMenunggu data tracking...";

        var monitor = canvasGO.AddComponent<ARPipelineMonitor>();
        monitor.diagnosticText = uiText;
        monitor.arCamera = camera;

        const string p2Path = "Assets/Scenes/P2_TrackingDiagnosticsScene.unity";
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), p2Path);

        // Set only the P2 scene as the startup scene.
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(p2Path, true)
        };

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeGameObject = canvasGO;

        EditorUtility.DisplayDialog("AR P2 Siap",
            "Scene P2 berhasil dibuat otomatis. Build Settings sudah diarahkan ke scene P2. " +
            "Pastikan Google ARCore aktif di Project Settings > XR Plug-in Management > Android, " +
            "lalu Build And Run.",
            "OK");
    }
}
