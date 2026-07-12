using UnityEngine;

namespace Chassis.UI
{
    /// <summary>
    /// Adjusts the camera's field of view dynamically to ensure that the horizontal
    /// playing field (the width of the box and slots) remains fully visible on all
    /// mobile screen aspect ratios (e.g. narrow iPhones, standard 9:16, wide iPads).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class MobileCameraFitter : MonoBehaviour
    {
        [Tooltip("The reference aspect ratio width (usually 9 for portrait).")]
        [SerializeField] private float referenceAspectX = 9f;

        [Tooltip("The reference aspect ratio height (usually 16 for portrait).")]
        [SerializeField] private float referenceAspectY = 16f;

        [Tooltip("The target camera Field of View for the reference aspect ratio (e.g. 60).")]
        [SerializeField] private float referenceFov = 60f;

        private Camera _camera;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            AdjustCamera();
        }

        private void Start()
        {
            AdjustCamera();
        }

#if UNITY_EDITOR
        private void Update()
        {
            // Allow real-time adjustments inside the Editor Game view when resizing aspect ratios
            AdjustCamera();
        }
#endif

        public void AdjustCamera()
        {
            if (_camera == null) return;

            float targetAspect = referenceAspectX / referenceAspectY;
            float currentAspect = (float)Screen.width / Screen.height;

            // If the screen is narrower than the reference aspect ratio (e.g. taller/narrower portrait iPhone),
            // we must increase the vertical FOV to keep the horizontal boundary fully visible.
            if (currentAspect < targetAspect)
            {
                float horizontalFovRad = 2f * Mathf.Atan(Mathf.Tan(referenceFov * Mathf.Deg2Rad / 2f) * targetAspect);
                float newVerticalFov = 2f * Mathf.Atan(Mathf.Tan(horizontalFovRad / 2f) / currentAspect) * Mathf.Rad2Deg;
                _camera.fieldOfView = newVerticalFov;
            }
            else
            {
                // For wider screens (e.g., standard 9:16 or iPad standard), keep reference FOV
                _camera.fieldOfView = referenceFov;
            }
        }
    }
}
