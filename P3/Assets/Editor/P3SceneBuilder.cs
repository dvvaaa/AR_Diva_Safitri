using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using UnityEngine.UI;
using System.IO;

public static class P3SceneBuilder
{
    private const string ScenePath = "Assets/Scenes/P3_ShaderRenderingScene.unity";

    [MenuItem("AR P3/BUAT SCENE P3 SIAP BUILD (KLIK SEKALI)")]
    public static void CreateP3Scene()
    {
        // Bangun fondasi AR dari proyek P1/P2 yang diberikan.
        ARProjectSetup.CreateScene();

        Camera arCamera = Camera.main;
        ARCameraManager cameraManager = Object.FindObjectOfType<ARCameraManager>();
        ARPlaneManager planeManager = Object.FindObjectOfType<ARPlaneManager>();
        if (arCamera == null || cameraManager == null || planeManager == null)
        {
            EditorUtility.DisplayDialog("AR P3", "Komponen AR belum siap. Tunggu Package Manager dan periksa Console.", "OK");
            return;
        }

        cameraManager.requestedLightEstimation = LightEstimation.AmbientIntensity |
            LightEstimation.AmbientColorTemperature | LightEstimation.AmbientColor;

        // Directional Light + estimasi cahaya dari kamera AR.
        GameObject lightGO = GameObject.Find("Directional Light");
        if (lightGO == null) lightGO = new GameObject("Directional Light");
        Light dirLight = lightGO.GetComponent<Light>();
        if (dirLight == null) dirLight = lightGO.AddComponent<Light>();
        dirLight.type = LightType.Directional;
        dirLight.intensity = 1.0f;
        lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        ARLightEstimator estimator = lightGO.GetComponent<ARLightEstimator>();
        if (estimator == null) estimator = lightGO.AddComponent<ARLightEstimator>();
        estimator.arCameraManager = cameraManager;

        // Pakai shader shadow receiver pada prefab bidang yang dibuat oleh P1.
        const string planePrefabPath = "Assets/Generated/ARPlaneVisual.prefab";
        GameObject planePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(planePrefabPath);
        Material shadowMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/P3_ShaderRendering/Materials/M_ShadowPlane.mat");
        if (planePrefab != null && shadowMat != null)
        {
            GameObject editablePlane = PrefabUtility.LoadPrefabContents(planePrefabPath);
            MeshRenderer renderer = editablePlane.GetComponent<MeshRenderer>();
            if (renderer != null) renderer.sharedMaterial = shadowMat;
            PrefabUtility.SaveAsPrefabAsset(editablePlane, planePrefabPath);
            PrefabUtility.UnloadPrefabContents(editablePlane);
            planeManager.planePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(planePrefabPath);
        }

        // Objek virtual contoh untuk ditempatkan dengan tap pada bidang terdeteksi.
        GameObject cubePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Generated/Cube_10cm.prefab");
        TapToPlaceObject placement = Object.FindObjectOfType<TapToPlaceObject>();
        if (placement != null) placement.objectToPlace = cubePrefab;

        // Mask depth disediakan sebagai demonstrasi manual dan nonaktif secara default.
        GameObject mask = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        mask.name = "DepthMask_Demo (opsional - aktifkan untuk uji occlusion virtual)";
        mask.transform.position = new Vector3(0f, 0.5f, 1.0f);
        mask.transform.localScale = new Vector3(0.35f, 0.5f, 0.35f);
        Material maskMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/P3_ShaderRendering/Materials/M_DepthMask.mat");
        if (maskMat != null) mask.GetComponent<Renderer>().sharedMaterial = maskMat;
        mask.SetActive(false);

        // Petunjuk penggunaan pada layar.
        GameObject canvasGO = new GameObject("P3_InstructionsCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        GameObject panel = new GameObject("InstructionPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasGO.transform, false);
        RectTransform pr = panel.GetComponent<RectTransform>();
        pr.anchorMin = new Vector2(0, 1); pr.anchorMax = new Vector2(0, 1); pr.pivot = new Vector2(0, 1);
        pr.anchoredPosition = new Vector2(20, -20); pr.sizeDelta = new Vector2(1000, 310);
        panel.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.62f);
        GameObject label = new GameObject("P3_Instructions", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(panel.transform, false);
        RectTransform lr = label.GetComponent<RectTransform>();
        lr.anchorMin = Vector2.zero; lr.anchorMax = Vector2.one; lr.offsetMin = new Vector2(22, 16); lr.offsetMax = new Vector2(-22, -16);
        Text txt = label.GetComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); txt.fontSize = 28; txt.color = Color.white;
        txt.alignment = TextAnchor.UpperLeft; txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow; txt.resizeTextForBestFit = true;
        txt.resizeTextMinSize = 18; txt.resizeTextMaxSize = 28;
        txt.text = "PRAKTIKUM 3 - RENDERING & SHADER AR\n" +
            "1. Arahkan kamera ke lantai/meja bertekstur sampai bidang terdeteksi.\n" +
            "2. Sentuh bidang untuk meletakkan kubus virtual 10 cm.\n" +
            "3. Light Estimation mengikuti cahaya lingkungan.\n" +
            "4. Depth Mask tersedia di Hierarchy (nonaktif secara default).";

        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Selection.activeGameObject = canvasGO;
        EditorUtility.DisplayDialog("AR P3 Siap", "Scene P3 berhasil dibuat dan dipilih untuk Build Settings. Periksa ARCore Android sebelum Build And Run.", "OK");
    }
}
