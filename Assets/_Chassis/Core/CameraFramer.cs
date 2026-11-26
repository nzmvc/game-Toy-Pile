using UnityEngine;

namespace Chassis.Core
{
    /// <summary>
    /// Adjusts the camera position on Start to ensure the physics pile floor width 
    /// is fully visible with a margin on screen aspect ratios narrower/wider than default.
    /// Only pulls back, never zooms in.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFramer : MonoBehaviour
    {
        [Tooltip("Half boundary of the floor (default floor size 6.0, half is 3.0).")]
        [SerializeField] private float floorHalfWidth = 3.0f;

        [Tooltip("Safety margin multiplier for framing.")]
        [SerializeField] private float margin = 1.1f;

        [Tooltip("The center of the pile to check distance to. If null, Vector3.zero is used.")]
        [SerializeField] private Transform pileCenter;

        private void Start()
        {
            Camera cam = GetComponent<Camera>();
            if (cam == null) return;

            Vector3 centerPos = pileCenter != null ? pileCenter.position : Vector3.zero;
            Vector3 camToCenter = centerPos - cam.transform.position;
            float D = Vector3.Dot(camToCenter, cam.transform.forward);

            // Compute horizontal half-FOV angle in radians: hFOV = atan(tan(vFOV/2) * aspect)
            float vFOV_rad = cam.fieldOfView * Mathf.Deg2Rad;
            float hFOV_half_rad = Mathf.Atan(Mathf.Tan(vFOV_rad / 2f) * cam.aspect);

            float visibleHalfWidth = D * Mathf.Tan(hFOV_half_rad);
            float targetHalfWidth = floorHalfWidth * margin;

            // If the visible width is less than required, pull the camera back
            if (visibleHalfWidth < targetHalfWidth)
            {
                float D_required = targetHalfWidth / Mathf.Tan(hFOV_half_rad);
                float delta_D = D_required - D;
                if (delta_D > 0f)
                {
                    cam.transform.position -= cam.transform.forward * delta_D;
                    Debug.Log($"[CameraFramer] Camera pulled back by {delta_D:F2} units. New Distance: {D_required:F2} units.");
                }
            }
        }
    }
}
