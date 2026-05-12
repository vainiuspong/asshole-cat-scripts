using UnityEngine;

/// <summary>
/// Orbiting third-person camera.
/// Replaces PlayerCamera.
///
/// SETUP:
///   1. Remove your old PlayerCamera component.
///   2. Add this script directly to your Camera GameObject (or a parent of it).
///   3. Drag your character's Transform into the Target slot.
///   4. Tweak Pivot Offset Y so the camera orbits around the character's chest/head,
///      not its feet (1.5 is a good starting point for human-sized characters).
/// </summary>
[DisallowMultipleComponent]
public class OrbitCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] Transform target;
    [SerializeField] Vector3   pivotOffset = new Vector3(0f, 1.5f, 0f); // raise to orbit chest/head

    [Header("Mouse")]
    [SerializeField] float sensitivity   = 3f;
    [SerializeField] float minPitch      = -15f; // how far down the camera can look
    [SerializeField] float maxPitch      =  70f; // how far up   the camera can look

    [Header("Distance")]
    [SerializeField] float distance      = 5f;
    [SerializeField] float minDistance   = 1.5f;
    [SerializeField] float maxDistance   = 12f;
    [SerializeField] float zoomSpeed     = 5f;

    [Header("Collision")]
    [SerializeField] LayerMask collisionMask  = ~0;    // collide with everything by default
    [SerializeField] float     collisionRadius = 0.25f;

    // -------------------------------------------------------------------------

    float yaw;
    float pitch = 15f;

    void Start()
    {
        // Inherit current yaw so the camera doesn't snap on play
        yaw = transform.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    void LateUpdate()
    {
        // LateUpdate runs after all Update calls so the character has already moved this frame

        if (target == null) return;

        // ── Rotate ────────────────────────────────────────────────────────────
        yaw   += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity; // subtract so mouse-up looks up
        pitch  = Mathf.Clamp(pitch, minPitch, maxPitch);

        // ── Zoom ──────────────────────────────────────────────────────────────
        distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        distance  = Mathf.Clamp(distance, minDistance, maxDistance);

        // ── Position ──────────────────────────────────────────────────────────
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3    pivot    = target.position + pivotOffset;
        Vector3    dir      = rotation * -Vector3.forward; // points from pivot toward camera

        // ── Collision — pull camera in if geometry is in the way ──────────────
        float actualDistance = distance;
        if (Physics.SphereCast(pivot, collisionRadius, dir, out RaycastHit hit, distance, collisionMask))
            actualDistance = Mathf.Max(hit.distance - collisionRadius * 2f, minDistance);

        transform.SetPositionAndRotation(pivot + dir * actualDistance, rotation);
    }
}
