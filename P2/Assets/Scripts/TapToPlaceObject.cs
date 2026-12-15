using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARRaycastManager))]
public class TapToPlaceObject : MonoBehaviour
{
    [Header("Pengaturan Objek Virtual")]
    [Tooltip("Prefab objek 3D yang akan diletakkan di dunia nyata")]
    public GameObject objectToPlace;

    private ARRaycastManager arRaycastManager;
    private GameObject spawnedObject;
    private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();

    void Awake()
    {
        arRaycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (objectToPlace == null || Input.touchCount == 0) return;

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;

        if (arRaycastManager.Raycast(touch.position, Hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = Hits[0].pose;

            if (spawnedObject == null)
                spawnedObject = Instantiate(objectToPlace, hitPose.position, hitPose.rotation);
            else
            {
                spawnedObject.transform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
            }

            Debug.Log("Objek AR diletakkan/dipindahkan pada: " + hitPose.position);
        }
    }
}
