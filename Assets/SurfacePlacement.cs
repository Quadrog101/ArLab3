using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class SurfacePlacement : MonoBehaviour
{
    [SerializeField] ARRaycastManager raycasts;
    [SerializeField] ARAnchorManager anchors;
    [SerializeField] GameObject cube;
    readonly List<ARRaycastHit> hits = new();

    void Update()
    {
        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
            return;

        var point = pointer.position.ReadValue();
        if (Physics.Raycast(Camera.main.ScreenPointToRay(point), out var hit) &&
            hit.collider.GetComponentInParent<ARAnchor>() is ARAnchor selected)
        {
            anchors.TryRemoveAnchor(selected);
            return;
        }

        if (!raycasts.Raycast(point, hits, TrackableType.PlaneWithinPolygon) ||
            hits[0].trackable is not ARPlane plane)
            return;

        var anchor = anchors.AttachAnchor(plane, hits[0].pose);
        if (anchor != null)
            Instantiate(cube, anchor.transform);
    }
}
