using UnityEngine;
using UnityEngine.UI;

namespace Chassis.UI
{
    /// <summary>
    /// Configures a Canvas and its CanvasScaler for optimal mobile portrait display.
    /// Attach to the same GameObject as the Canvas component.
    ///
    /// Design reference resolution: 1080×1920 (9:16 portrait).
    /// Uses "Scale With Screen Size" mode with 0.5 match to balance
    /// width/height scaling across different aspect ratios (9:16 to 9:21).
    /// </summary>
    [RequireComponent(typeof(Canvas))]
    [RequireComponent(typeof(CanvasScaler))]
    public class MobileCanvasConfig : MonoBehaviour
    {
        [Header("Reference Resolution")]
        [Tooltip("Design reference width in pixels (portrait).")]
        [SerializeField] private int referenceWidth = 1080;

        [Tooltip("Design reference height in pixels (portrait).")]
        [SerializeField] private int referenceHeight = 1920;

        [Header("Scaling")]
        [Tooltip("0 = match width, 1 = match height, 0.5 = balanced. " +
                 "0.5 recommended for portrait hyper-casual games.")]
        [Range(0f, 1f)]
        [SerializeField] private float matchWidthOrHeight = 0.5f;

        [Tooltip("Pixels per unit for UI sprites. 100 is Unity default.")]
        [SerializeField] private float referencePixelsPerUnit = 100f;

        [Header("Orientation Lock")]
        [Tooltip("Force portrait orientation at runtime.")]
        [SerializeField] private bool forcePortrait = true;

        private void Awake()
        {
            ConfigureCanvasScaler();

            if (forcePortrait)
            {
                ForcePortraitOrientation();
            }

            LogScreenInfo();
        }

        /// <summary>
        /// Configures the CanvasScaler for mobile portrait scaling.
        /// </summary>
        private void ConfigureCanvasScaler()
        {
            CanvasScaler scaler = GetComponent<CanvasScaler>();
            if (scaler == null) return;

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(referenceWidth, referenceHeight);
            scaler.matchWidthOrHeight = matchWidthOrHeight;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.referencePixelsPerUnit = referencePixelsPerUnit;
        }

        /// <summary>
        /// Locks screen orientation to portrait only.
        /// This is a runtime enforcement — Player Settings should also be set.
        /// </summary>
        private void ForcePortraitOrientation()
        {
            Screen.orientation = ScreenOrientation.Portrait;
            Screen.autorotateToPortrait = true;
            Screen.autorotateToPortraitUpsideDown = false;
            Screen.autorotateToLandscapeLeft = false;
            Screen.autorotateToLandscapeRight = false;
        }

        /// <summary>
        /// Returns the current device aspect ratio (height / width for portrait).
        /// </summary>
        public static float GetAspectRatio()
        {
            float width = Mathf.Min(Screen.width, Screen.height);
            float height = Mathf.Max(Screen.width, Screen.height);
            return height / width;
        }

        /// <summary>
        /// Returns a classification string for the current aspect ratio.
        /// Useful for adaptive layout decisions.
        /// </summary>
        public static string GetAspectRatioCategory()
        {
            float ratio = GetAspectRatio();

            if (ratio < 1.5f)
                return "tablet";    // iPad ~1.33 (3:4)
            if (ratio < 1.85f)
                return "standard";  // 9:16 = 1.78
            if (ratio < 2.1f)
                return "tall";      // 9:19 = 2.11, 9:18 = 2.0
            return "extra-tall";    // 9:20+ = 2.22+
        }

        /// <summary>
        /// Returns whether the current device has a "tall" or "extra-tall" screen
        /// (longer than standard 9:16). Useful for repositioning UI elements.
        /// </summary>
        public static bool IsTallScreen()
        {
            string category = GetAspectRatioCategory();
            return category == "tall" || category == "extra-tall";
        }

        /// <summary>
        /// Returns whether the current device is in tablet/iPad aspect ratio.
        /// Game area should be centered with pillarbox if true.
        /// </summary>
        public static bool IsTablet()
        {
            return GetAspectRatioCategory() == "tablet";
        }

        private void LogScreenInfo()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log($"[MobileCanvasConfig] Screen: {Screen.width}×{Screen.height}, " +
                      $"DPI: {Screen.dpi}, Aspect: {GetAspectRatio():F2} ({GetAspectRatioCategory()}), " +
                      $"SafeArea: {Screen.safeArea}");
#endif
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            // Live update in editor when values change
            ConfigureCanvasScaler();
        }
#endif
    }
}
