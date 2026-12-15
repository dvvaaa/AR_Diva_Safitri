using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation;
using Unity.XR.CoreUtils;
using System.IO;

public static class ARProjectSetup
{
    private const string Generated = "Assets/Generated";
    private const string ScenePath = "Assets/Scenes/AR_P1.unity";

    [MenuItem("AR Praktikum P1/Buat Scene AR Otomatis")]
    public static void CreateScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        Directory.CreateDirectory(Generated);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var session = new GameObject("AR Session");
        session.AddComponent<ARSession>();
        session.AddComponent<ARInputManager>();

        var originObject = new GameObject("XR Origin (Mobile AR)");
        var origin = originObject.AddComponent<XROrigin>();
        originObject.AddComponent<ARPlaneManager>();
        originObject.AddComponent<ARPointCloudManager>();
        originObject.AddComponent<ARRaycastManager>();
        var placement = originObject.AddComponent<TapToPlaceObject>();

        var cameraObject = new GameObject("AR Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(originObject.transform, false);
        cameraObject.transform.localPosition = Vector3.zero;
        cameraObject.transform.localRotation = Quaternion.identity;
        var camera = cameraObject.AddComponent<Camera>();
        camera.nearClipPlane = 0.1f;
        cameraObject.AddComponent<ARCameraManager>();
        cameraObject.AddComponent<ARCameraBackground>();
        origin.Camera = camera;
        origin.CameraFloorOffsetObject = null;
        origin.RequestedTrackingOriginMode = XROrigin.TrackingOriginMode.Device;

        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube_10cm";
        cube.transform.localScale = Vector3.one * 0.1f;
        var mat = new Material(Shader.Find("Standard"));
        mat.color = new Color(0.15f, 0.65f, 1f);
        mat.name = "CubeBlue";
        cube.GetComponent<Renderer>().sharedMaterial = mat;
        var cubePrefabPath = Generated + "/Cube_10cm.prefab";
        PrefabUtility.SaveAsPrefabAsset(cube, cubePrefabPath);
        Object.DestroyImmediate(cube);
        placement.objectToPlace = AssetDatabase.LoadAssetAtPath<GameObject>(cubePrefabPath);

        // Prefab bidang sederhana untuk divisualisasikan ARPlaneManager.
        var plane = new GameObject("AR Plane Visual");
        plane.AddComponent<MeshFilter>();
        plane.AddComponent<MeshRenderer>();
        plane.AddComponent<ARPlaneMeshVisualizer>();
        var planeMat = new Material(Shader.Find("Standard"));
        planeMat.color = new Color(0.2f, 0.75f, 1f, 0.22f);
        planeMat.name = "PlaneTransparentBlue";
        planeMat.SetFloat("_Mode", 3);
        planeMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        planeMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        planeMat.SetInt("_ZWrite", 0);
        planeMat.DisableKeyword("_ALPHATEST_ON");
        planeMat.EnableKeyword("_ALPHABLEND_ON");
        planeMat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        planeMat.renderQueue = 3000;
        plane.GetComponent<MeshRenderer>().sharedMaterial = planeMat;
        var planePrefabPath = Generated + "/ARPlaneVisual.prefab";
        PrefabUtility.SaveAsPrefabAsset(plane, planePrefabPath);
        Object.DestroyImmediate(plane);

        var planeManager = originObject.GetComponent<ARPlaneManager>();
        planeManager.planePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(planePrefabPath);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeGameObject = originObject;
        EditorUtility.DisplayDialog("AR Praktikum P1",
            "Scene AR_P1 berhasil dibuat. Pastikan ARCore diaktifkan melalui Project Settings > XR Plug-in Management > Android.",
            "OK");
    }
}
