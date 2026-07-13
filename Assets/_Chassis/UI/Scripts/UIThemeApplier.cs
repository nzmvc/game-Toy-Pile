using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Chassis.UI
{
    /// <summary>
    /// Applies a <see cref="UITheme"/> to registered UI graphics on Awake, so the palette/font
    /// can be tuned in one asset instead of hand-editing every Image/TMP component in the scene.
    /// İNSAN GÖREVİ: bu component'i Canvas'a ekle, bir UITheme asset'i oluştur (Create > Chassis
    /// > UI Theme) ve aşağıdaki listelere ilgili HUD/Win/Fail/Settings Image ve TMP_Text
    /// referanslarını Inspector'dan sürükle.
    /// </summary>
    public class UIThemeApplier : MonoBehaviour
    {
        [SerializeField] private UITheme theme;

        [Header("Arka Plan")]
        [SerializeField] private List<Image> backgroundImages = new List<Image>();
        [SerializeField] private List<Image> hudPanelImages = new List<Image>();

        [Header("Butonlar")]
        [SerializeField] private List<Image> primaryButtonImages = new List<Image>();
        [SerializeField] private List<Image> secondaryButtonImages = new List<Image>();

        [Header("Durum Görselleri")]
        [SerializeField] private List<Image> winImages = new List<Image>();
        [SerializeField] private List<Image> failImages = new List<Image>();

        [Header("Metin")]
        [SerializeField] private List<TMP_Text> themedTexts = new List<TMP_Text>();
        [Tooltip("Buton üzerindeki TMP metinleri — theme.buttonTextColor uygulanır (kontrast fix).")]
        [SerializeField] private List<TMP_Text> buttonTexts = new List<TMP_Text>();

        private void Awake()
        {
            if (theme == null)
            {
                Debug.LogWarning("[UIThemeApplier] Tema atanmamış — placeholder renkler kalır.");
                return;
            }

            Apply(backgroundImages, theme.backgroundColor);
            Apply(hudPanelImages, theme.hudPanelColor);
            Apply(primaryButtonImages, theme.buttonPrimaryColor);
            Apply(secondaryButtonImages, theme.buttonSecondaryColor);
            Apply(winImages, theme.winColor);
            Apply(failImages, theme.failColor);

            foreach (var text in buttonTexts)
            {
                if (text != null) text.color = theme.buttonTextColor;
            }

            if (theme.gameFont != null)
            {
                foreach (var text in themedTexts)
                {
                    if (text != null) text.font = theme.gameFont;
                }
                foreach (var text in buttonTexts)
                {
                    if (text != null) text.font = theme.gameFont;
                }
            }
        }

        private static void Apply(List<Image> images, Color color)
        {
            foreach (var image in images)
            {
                if (image != null) image.color = color;
            }
        }
    }
}
