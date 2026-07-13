using UnityEngine;
using TMPro;

namespace Chassis.UI
{
    /// <summary>
    /// Centralizes the visual identity (palette + font) so it can be tuned from the Inspector
    /// instead of hand-editing scene/prefab colors one by one. Replaces the "v1 placeholder"
    /// gray/blue palette described in 09-SCREEN_DESIGN.md with a warm palette matching the
    /// Low-Poly toy set. Applied at runtime by <see cref="UIThemeApplier"/>.
    /// </summary>
    [CreateAssetMenu(fileName = "UITheme", menuName = "Chassis/UI Theme")]
    public class UITheme : ScriptableObject
    {
        [Header("Arka Plan")]
        [Tooltip("Ana arka plan rengi. Placeholder gri (#F0F0F0) yerine sıcak krem tonu.")]
        public Color backgroundColor = new Color(0.98f, 0.94f, 0.87f); // #FAF0DE

        [Header("HUD")]
        [Tooltip("HUD panel arka planı (yarı saydam sıcak beyaz).")]
        public Color hudPanelColor = new Color(1f, 0.98f, 0.94f, 0.85f);

        [Header("Butonlar")]
        [Tooltip("Birincil aksiyon butonu (Play, Next, Devam Et). Jenerik maviyi değiştirir.")]
        public Color buttonPrimaryColor = new Color(1f, 0.60f, 0.36f); // sıcak turuncu-mercan
        [Tooltip("İkincil/rewarded buton rengi. Jenerik turuncuyu değiştirir.")]
        public Color buttonSecondaryColor = new Color(0.45f, 0.78f, 0.60f); // pastel nane yeşili
        [Tooltip("Buton metin rengi. Beyaz metin mercan/nane üzerinde ~2:1 kontrast veriyordu " +
                 "(WCAG 4.5:1 ister) — koyu sıcak kahve tonu okunabilirliği garanti eder.")]
        public Color buttonTextColor = new Color(0.23f, 0.18f, 0.13f); // #3A2E22

        [Header("Durum Renkleri")]
        public Color winColor = new Color(0.30f, 0.75f, 0.45f);
        public Color failColor = new Color(0.90f, 0.40f, 0.38f);

        [Header("Tipografi")]
        [Tooltip("İNSAN GÖREVİ: Google Fonts'tan yuvarlak/oyunsu bir aile (Fredoka, Baloo 2 " +
                 "veya Nunito) indirilip TMP Font Asset Creator ile SDF font oluşturulmalı, " +
                 "sonra bu alana atanmalı. Boşsa TMP varsayılanı kullanılır.")]
        public TMP_FontAsset gameFont;
    }
}
