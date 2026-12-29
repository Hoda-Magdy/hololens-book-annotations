using UnityEngine;

/// <summary>
/// Put this on the annotation panel prefab (or its Canvas). Keeps the panel
/// facing the HoloLens wearer so text stays readable regardless of the
/// angle they approach the book from. This is the simplest possible
/// substitute for MRTK's Billboard solver, no MRTK dependency needed.
/// </summary>
public class FaceCamera : MonoBehaviour
{
    private Transform cam;

    private void Start()
    {
        if (Camera.main != null)
        {
            cam = Camera.main.transform;
        }
    }

    private void LateUpdate()
    {
        if (cam == null)
        {
            return;
        }
        // Face the camera, but only rotate around Y so the panel doesn't tilt
        // up/down and look strange when the wearer looks up or down at it.
        Vector3 direction = transform.position - cam.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }
        transform.rotation = Quaternion.LookRotation(direction);
    }
}
