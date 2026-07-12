# Ekran Tasarım Rehberi — Toy Pile

**Makine 4 Çıktısı (v1)** · Portre · Tek Parmak · Hyper-Casual

---

## 1. Referans Çözünürlük & Oryantasyon

| Parametre | Değer | Not |
|---|---|---|
| Oryantasyon | **Portrait (dikey)** | Player Settings + runtime kilit |
| Referans çözünürlük | **1080 × 1920** | 9:16, en yaygın Android |
| Canvas Scaler modu | `Scale With Screen Size` | `MobileCanvasConfig.cs` tarafından yönetilir |
| Match (Width/Height) | **0.5** | En/boy dengesini korur |
| Safe Area | **Zorunlu** | `SafeAreaFitter.cs` bileşeni |

---

## 2. Desteklenen En-Boy Oranları

| Kategori | Oran | Örnekler | Strateji |
|---|---|---|---|
| **Tablet** | ~3:4 (1.33) | iPad Mini/Air | Oyun alanı merkezde, yanlar boş (pillarbox) |
| **Standart** | 9:16 (1.78) | Samsung S serisi, Pixel | Referans tasarım |
| **Uzun** | 9:18–9:19 (2.0–2.11) | Samsung A serisi | Oyun alanına ekstra yükseklik |
| **Ekstra uzun** | 9:20–9:21 (2.22+) | Xiaomi, Motorola | Oyun alanına daha fazla yükseklik |

Kod tarafında `MobileCanvasConfig.GetAspectRatioCategory()` ile runtime'da kategori algılanır.

---

## 3. Ekran Düzeni (Layout Anatomisi)

```
┌──────────────────────────────────┐
│          SAFE AREA TOP           │ ← Notch / Dynamic Island
├──────────────────────────────────┤
│                                  │
│   Level: 12    ⚡ Score: 450     │ ← HUD BAR (~%5)
│   [Progress ████████░░░░]        │   Seviye no, skor, ilerleme çubuğu
│                                  │
├──────────────────────────────────┤
│                                  │
│                                  │
│                                  │
│         OYUN ALANI               │ ← ANA ALAN (~%60-65)
│    Tile yığını + fizik simülasyonu│  Kamera bu bölgeyi çerçeveler
│    Dokunma/tap etkileşim alanı   │  Parmak burada çalışır
│                                  │
│                                  │
│                                  │
├──────────────────────────────────┤
│                                  │
│   [🔀 Shuffle]    [➕ +Slot]     │ ← BOOSTER BAR (~%8)
│                                  │   Aktif güçlendirme butonları
├──────────────────────────────────┤
│                                  │
│   ┌────┬────┬────┬────┬────┬────┬────┐ │
│   │ 🧸 │ 🎲 │ 🧸 │    │    │    │    │ │ ← TILE BAR (~%15)
│   └────┴────┴────┴────┴────┴────┴────┘ │   7 slot, match-3 alanı
│                                  │   Ekranın en altında sabit
├──────────────────────────────────┤
│          SAFE AREA BOTTOM        │ ← Gesture bar (iOS/Android)
└──────────────────────────────────┘
```

### Alan Yüzdeleri (referans 1920px yükseklik)

| Alan | Yüzde | ~Piksel (1920) | Not |
|---|---|---|---|
| HUD Bar | %5 | ~96px | Seviye, skor, ilerleme |
| Oyun Alanı | %60-65 | ~1150-1250px | Tile yığını, fizik alanı |
| Booster Bar | %8 | ~154px | Shuffle, +Slot butonları |
| Tile Bar | %15 | ~288px | 7 slotluk toplama çubuğu |
| Safe Area (üst+alt) | %7-12 | değişken | Cihaza bağlı |

---

## 4. Safe Area Kuralları

### Ne korunur?
- **Üst kısım**: HUD bar notch'un altında başlar
- **Alt kısım**: Tile bar gesture bar'ın üstünde biter
- **Oyun alanı arka planı**: Safe area dışına taşabilir (görsel süreklilik)

### Nasıl uygulanır?

1. Canvas hiyerarşisi:
```
Canvas (MobileCanvasConfig)
├── SafeAreaRoot (SafeAreaFitter)     ← Tüm UI elemanları bunun çocuğu
│   ├── HUD Panel
│   ├── Game Area (RectTransform)
│   ├── Booster Bar
│   └── Tile Bar
└── Background (tam ekran)            ← Safe area dışı, arka plan rengi/görseli
```

2. `SafeAreaFitter.cs` bileşeni `SafeAreaRoot` objesine eklenir
3. `MobileCanvasConfig.cs` bileşeni Canvas objesine eklenir

---

## 5. Dokunma Alanı (Touch Target) Kuralları

| Kural | Minimum Boyut | Not |
|---|---|---|
| Buton minimum boyut | **48×48 dp** (~144px @3x) | Apple/Google HIG standardı |
| Tile dokunma alanı | **60×60 dp** (~180px @3x) | Oyun elemanları biraz daha büyük |
| Butonlar arası mesafe | **≥8 dp** (~24px @3x) | Yanlışlıkla basmayı önler |
| Tile bar slot boyutu | **~100×100 dp** | 7 slot yan yana sığmalı |

---

## 6. Tipografi (v1 — Minimal)

| Kullanım | Font | Boyut (dp) | Not |
|---|---|---|---|
| HUD text | TextMeshPro default | 24-28 | Skor, seviye no |
| Buton text | TextMeshPro default | 20-24 | Shuffle, Continue |
| Büyük başlık | TextMeshPro default | 36-48 | "KAZANDIN!", "KAYBETTİN" |
| Küçük metin | TextMeshPro default | 16-18 | Settings etiketleri |

> **v2'de** Google Fonts'tan bir font ailesi seçilecek (Outfit, Nunito veya Fredoka — yuvarlak, oyunsu).

---

## 7. Renk Paleti (v1 — Placeholder)

| Kullanım | Renk | Hex |
|---|---|---|
| Arka plan | Açık gri | `#F0F0F0` |
| HUD bar arka plan | Yarı saydam beyaz | `#FFFFFF CC` |
| Başarı/Win | Yeşil | `#4CAF50` |
| Başarısızlık/Fail | Kırmızı | `#F44336` |
| Buton birincil | Mavi | `#2196F3` |
| Buton ikincil | Turuncu | `#FF9800` |

> **v2'de** oyunun temasına uygun bir renk paleti tasarlanacak.

---

## 8. Ekran Akışı (Screen Flow)

```
Boot → MainMenu → Playing (HUD) → Win → [İnterstitial] → Playing
                                 → Fail → [Rewarded] → Playing
                                        → Retry → Playing
MainMenu → Settings (overlay)
```

| Ekran | Temel Elemanlar |
|---|---|
| MainMenu | Play butonu, seviye/streak göstergesi |
| HUD | Level no, ilerleme, booster butonları, tile bar |
| Win | "Kazandın!" + skor + coin ödülü + 2x reklam butonu + devam |
| Fail | "Kaybettin!" + devam (rewarded) + tekrar dene |
| Settings | Ses/haptik toggle, geri butonu |

---

## 9. Adaptif Layout Kuralları

### Tablet (3:4)
- Oyun alanı max genişliği sınırlanır (~700dp)
- Yan taraflarda arka plan rengi görünür (pillarbox)
- Tile bar ve HUD genişliği oyun alanıyla aynı

### Uzun/Ekstra uzun ekran (9:19+)
- Ekstra dikey alan oyun alanına verilir (daha çok tile görebilirsin)
- HUD ve tile bar boyutları sabit kalır
- `MobileCanvasConfig.IsTallScreen()` ile kontrol edilir

---

## 10. Performans Notları

- **Overdraw**: Oyun alanı arka planı tek katman, UI overlay'ler saydam olmamalı
- **Batching**: UI elemanları mümkünse aynı atlas'tan
- **Target FPS**: 60 FPS (30'a düşmesi kabul edilemez)
- **Fizik**: 2D fizik FixedUpdate 50 Hz (default), UI bağımsız
