using UnityEngine;

namespace Chassis.UI
{
    /// <summary>
    /// Adjusts a RectTransform to fit within the device's safe area,
    /// protecting UI from notches, Dynamic Island, gesture bars, and rounded corners.
    /// Attach this to a child of the Canvas that acts as the "safe content root".
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform _rectTransform;
        private Rect _lastSafeArea = Rect.zero;
        private Vector2Int _lastScreenSize = Vector2Int.zero;
        private ScreenOrientation _lastOrientation = ScreenOrientation.AutoRotation;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            ApplySafeArea();
        }

        private void Update()
        {
            // Re-apply if screen changes (rotation, split-screen, etc.)
            if (_lastSafeArea != Screen.safeArea
                || _lastScreenSize.x != Screen.width
                || _lastScreenSize.y != Screen.height
                || _lastOrientation != Screen.orientation)
            {
                ApplySafeArea();
            }
        }

        /// <summary>
        /// Reads Screen.safeArea and adjusts anchor min/max to keep content
        /// inside the safe zone on all devices.
        /// </summary>
        private void ApplySafeArea()
        {
            Rect safeArea = Screen.safeArea;

            // Cache current state to avoid re-applying every frame
            _lastSafeArea = safeArea;
            _lastScreenSize = new Vector2Int(Screen.width, Screen.height);
            _lastOrientation = Screen.orientation;

            if (Screen.width <= 0 || Screen.height <= 0)
                return;

            // Convert safe area rect from pixel space to anchor space (0..1)
            Vector2 anchorMin = safeArea.position;
            Vector2 anchorMax = safeArea.position + safeArea.size;

            anchorMin.x /= Screen.width;
            anchorMin.y /= Screen.height;
            anchorMax.x /= Screen.width;
            anchorMax.y /= Screen.height;

            _rectTransform.anchorMin = anchorMin;
            _rectTransform.anchorMax = anchorMax;

            // Reset offsets — anchors handle the positioning entirely
            _rectTransform.offsetMin = Vector2.zero;
            _rectTransform.offsetMax = Vector2.zero;

#if UNITY_EDITOR
            Debug.Log($"[SafeAreaFitter] Applied safe area: {safeArea} → anchors ({anchorMin} - {anchorMax})");
#endif
        }

#if UNITY_EDITOR
        /// <summary>
        /// Editor helper: simulates common notch/safe area insets for testing.
        /// Called via context menu on the component.
        /// </summary>
        [ContextMenu("Simulate iPhone 15 Safe Area")]
        private void SimulateIPhone15()
        {
            _rectTransform = GetComponent<RectTransform>();
            // iPhone 15 Pro: 1179×2556, top inset ~59px, bottom ~34px (gesture bar)
            // Normalized: top = 59/2556 ≈ 0.023, bottom = 34/2556 ≈ 0.013
            _rectTransform.anchorMin = new Vector2(0f, 0.013f);
            _rectTransform.anchorMax = new Vector2(1f, 0.977f);
            _rectTransform.offsetMin = Vector2.zero;
            _rectTransform.offsetMax = Vector2.zero;
            Debug.Log("[SafeAreaFitter] Simulated iPhone 15 Pro safe area");
        }

        [ContextMenu("Simulate Android Notch Device")]
        private void SimulateAndroidNotch()
        {
            _rectTransform = GetComponent<RectTransform>();
            // Typical Android notch: ~90px top on 1080×2400 display, ~48px bottom gesture bar
            // Normalized: top = 90/2400 ≈ 0.0375, bottom = 48/2400 = 0.02
            _rectTransform.anchorMin = new Vector2(0f, 0.02f);
            _rectTransform.anchorMax = new Vector2(1f, 0.9625f);
            _rectTransform.offsetMin = Vector2.zero;
            _rectTransform.offsetMax = Vector2.zero;
            Debug.Log("[SafeAreaFitter] Simulated Android Notch safe area");
        }

        [ContextMenu("Reset to Full Screen")]
        private void ResetToFullScreen()
        {
            _rectTransform = GetComponent<RectTransform>();
            _rectTransform.anchorMin = Vector2.zero;
            _rectTransform.anchorMax = Vector2.one;
            _rectTransform.offsetMin = Vector2.zero;
            _rectTransform.offsetMax = Vector2.zero;
            Debug.Log("[SafeAreaFitter] Reset to full screen");
        }
#endif
    }
}
