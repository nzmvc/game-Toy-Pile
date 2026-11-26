# Ekran Tasarım Rehberi — Toy Pile

**Makine 4 Çıktısı (v1.1)** · Portre · Tek Parmak · Hyper-Casual
**Kod Senkron Durumu:** 🟡 Cihaz testi/onayı bekliyor (T-511 hariç kod tamamlandı)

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
| Tile bar slot boyutu | ⚠️ bkz. not | 7 slot yan yana sığmalı |

> **Düzeltme notu (2026-07-13):** Önceki "~100×100 dp" değeri yanlıştı — 7×100dp=700dp,
> 1080px@3x referans genişliğin (~360dp) neredeyse 2 katı, hiç sığmaz. Gerçekte
> `TileBar.slots` bir Canvas RectTransform değil, **3D world-space Transform** listesi
> (`TileBar.cs`) — dp/px birimi burada geçerli değil, kameranın gördüğü alana göre
> elle konumlandırılıyor. **İNSAN GÖREVİ:** cihazda/Play Mode'da 7 slotun da göründüğünü
> ve birbirine girmediğini doğrula; gerekirse `Main.unity`'deki slot transform
> pozisyonlarını/kamera FOV'unu ayarla.

---

## 6. Tipografi (v2 — hedef: Fredoka)

| Kullanım | Font | Boyut (dp) | Not |
|---|---|---|---|
| HUD text | Fredoka (hedef) | 24-28 | Skor, seviye no |
| Buton text | Fredoka (hedef) | 20-24 | Shuffle, Continue |
| Büyük başlık | Fredoka SemiBold (hedef) | 36-48 | "KAZANDIN!", "KAYBETTİN" |
| Küçük metin | Fredoka (hedef) | 16-18 | Settings etiketleri |

**Seçim gerekçesi:** Fredoka — yuvarlak, oyunsu, "toy" temasıyla uyumlu; Nunito/Outfit
alternatif olarak kalabilir. **İNSAN GÖREVİ (T-503'ün parçası):** Google Fonts'tan
Fredoka TTF indir, Unity'de Window > TextMeshPro > Font Asset Creator ile SDF font
asset'i üret, `UITheme.gameFont` alanına ata — TMP font import Unity Editor dışında
otomatikleştirilemez.

---

## 7. Renk Paleti (v2 — sıcak tema, kod: `UITheme.cs`)

Placeholder gri/mavi/turuncu palet değiştirildi — Low-Poly oyuncak setinin sıcak
tonlarıyla uyumlu, "satisfying" hissi destekleyen bir palet. Değerler `UITheme`
ScriptableObject'inde (Inspector'dan ince ayar yapılabilir):

| Kullanım | Renk | Hex (yaklaşık) |
|---|---|---|
| Arka plan | Sıcak krem | `#FAF0DE` |
| HUD bar arka plan | Yarı saydam sıcak beyaz | `#FFFAF0 D9` |
| Buton birincil (Play, Next, Devam Et) | Mercan/turuncu | `#FF9A5C` |
| Buton ikincil (rewarded) | Pastel nane yeşili | `#73C799` |
| Başarı/Win | Yeşil (biraz yumuşatıldı) | `#4CBF73` |
| Başarısızlık/Fail | Kırmızı (biraz yumuşatıldı) | `#E66661` |

**İNSAN GÖREVİ (T-503):** `Create > Chassis > UI Theme` ile bir `UITheme` asset'i
oluştur, `Main.unity`'deki Canvas'a `UIThemeApplier` component'i ekle, HUD/Win/Fail/
Settings ekranlarındaki ilgili `Image`/`TMP_Text` referanslarını Inspector'dan
listelere sürükle.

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

## 10. 3D Sahne ve Kamera Çerçevelemesi (2026-07-14 revizyonu)

Cihaz ekran görüntüsü incelemesi (Nazım, 2026-07-14): oyun alanı uzak bir masa
gibi küçük görünüyor, objeler minik, altta boş slot plakaları "anlamsız kareler"
olarak duruyor. Revizyon hedefi: **yığın ekranı doldursun, objeler dokunulası
görünsün.**

### 10.1 Kamera

| Parametre | Eski | Yeni | Not |
|---|---|---|---|
| Pozisyon | (0, 7.5, −8) | **(0, 10, −5.5)** | Daha yüksek, sahneye daha yakın |
| Rotasyon (X) | 40° | **55°** | Daha tepeden bakış — objelerin üst yüzü görünür, tap hedefleri netleşir |
| FOV | 50 | **50** (değişmedi) | Perspektif bozulmasını artırmamak için |

Tepeden bakış tap-to-match türünün standardıdır (objeler birbirini daha az
gizler, raycast hedefleri büyür). Kamera hâlâ hafif perspektifli — tam 90°
kuşbakışı yığın derinliği hissini öldürür, 55° tatlı nokta.

### 10.1a Portre En-Boy Uyumu (2026-07-14, ikinci revizyon)

Unity'de FOV **dikeydir**; portrede yatay görüş açısı en-boy oranıyla daralır.
Yukarıdaki kamera değerleriyle yığın merkezine mesafe ~11.4 birim; görünür
yarı genişlik:

| Ekran | Oran (G/Y) | Görünür yarı genişlik | 5×5 zemin (yarı 2.5) |
|---|---|---|---|
| 9:16 | 0.5625 | ~2.98 | Sığar |
| 9:19.5 | ~0.46 | ~2.44 | ❌ Kesilir |
| 9:21 | ~0.43 | ~2.27 | ❌ Kesilir |

**Sonuç — iki kural:**

1. **Oyun alanı portre oranlı dikdörtgendir, kare değil.** Dar eksen X (ekran
   yatayı), derin eksen Z (ekran dikeyine düşer — portrenin bol olduğu yön).
   Yeni zemin: **4.4 (X) × 5.6 (Z)** — bkz. §10.2.
2. **`CameraFramer` (yeni script, Chassis.Core):** `Start()`'ta gerçek ekran
   oranını okur; zemin genişliği + %10 marj yatay görüşe sığmıyorsa kamerayı
   bakış ekseni boyunca **geri çeker** (asla yaklaştırmaz — tablette fazladan
   marj kalır, kabul edilebilir "pillarbox" eşdeğeri). UI'daki
   `MobileCanvasConfig`'in 3D sahne karşılığıdır. (T-512)

> **⚠️ Bağımlılık:** `TileBar.slots` transformları **kameraya göre** elle
> konumlandırılmış world-space anchor'lardır (bkz. §5 düzeltme notu). Kamera
> pozisyonu/açısı değişince 7 slotun ekran-altı konumu bozulur — slot
> transformları yeni kamera çerçevesine göre **yeniden yerleştirilmek zorunda**
> (T-511'in parçası).

### 10.2 Zemin ve Fizik Kutusu

*(2026-07-14 ikinci revizyon: kare 5×5 yerine portre oranlı dikdörtgen — gerekçe §10.1a)*

| Parametre | Eski | Yeni |
|---|---|---|
| Zemin ölçeği | 4 × 0.2 × 4 | **4.4 (X) × 0.2 × 5.6 (Z)** |
| Duvarlar X | ±2.05 | **±2.25** (boyut 0.1 × 2 × 5.8) |
| Duvarlar Z | ±2.05 | **±2.85** (boyut 4.6 × 2 × 0.1) |
| Spawn aralığı X | ±1.2 | **±1.5** (duvara 0.75 tampon) |
| Spawn aralığı Z | ±1.2 | **±2.0** (duvara 0.85 tampon) |

### 10.3 Slot Plakaları

`TileBar.CreateVisualSlots()`'un ürettiği 7 adet %15 saydam plaka **gizlenir**
(`showSlotVisuals = false`). Bar doluluğu toplanan objelerle zaten okunur;
plakalar krem zeminde gürültüydü. Detay: 05-GAME_MECHANICS.md §2.1.

### 10.4 Obje Ölçeği

Özel prefablar ×1.4 (`GameConfig.tileScaleMultiplier`), primitif fallback
0.75→1.1. Detay: 05-GAME_MECHANICS.md §8.1.

> **İNSAN GÖREVİ (game feel — devredilemez):** Bu değerler başlangıç önerisidir.
> Kamera + ölçek + zemin kombinasyonu cihazda bizzat oynanarak doğrulanmalı:
> (a) 7 slot da ekranda mı, (b) en kenardaki obje tap'lenebiliyor mu,
> (c) şok dalgasında objeler kutu dışına taşmıyor mu.

---

## 11. Performans Notları

- **Overdraw**: Oyun alanı arka planı tek katman, UI overlay'ler saydam olmamalı
- **Batching**: UI elemanları mümkünse aynı atlas'tan
- **Target FPS**: 60 FPS (30'a düşmesi kabul edilemez)
- **Fizik**: 2D fizik FixedUpdate 50 Hz (default), UI bağımsız

---

## 12. Değişiklik Geçmişi
*Yalnız kodu zaten yazılmış bir bölüm değişince satır ekle. Kod Etkisi "Var" ise
`14-BACKLOG.md` → Tasarım Senkron Görevleri'ne T-5xx aç, rozeti 🔴/🟡 yap.*

| Tarih | Değişen bölüm | Özet | Kod Etkisi | Backlog | Durum |
|---|---|---|---|---|---|
| 2026-07-13 | §6/§7 (renk paleti + tipografi) | Placeholder gri/mavi/turuncu palet yerine sıcak tema altyapısı (UITheme) planı | Var — Unity'de wiring gerekiyor | T-503 | 🟢 Uygulandı |
| 2026-07-14 | §10 (yeni: 3D sahne ve kamera) | Kamera açısı dikleştirildi (70°); zemin **6.0×8.0**; slot plakaları gizlendi; obje ölçeği ×2.8 (2 kat büyütüldü); score text'leri siyah yapıldı | Var — `Main.unity`, `TileBar.cs`, `GameConfig`, `SetupGameFactory.cs`, `TileMatchTestBootstrap.cs` | T-507, T-510, T-511 | 🟡 Cihaz onayı bekliyor (T-511 bekliyor) |
| 2026-07-14 | §10.1a/§10.2 (portre düzeltmesi) | Kare zemin uzun ekranlarda kesiliyordu → dikdörtgen 6.0×8.0 + aspect'e göre kamera geri çeken `CameraFramer` (`floorHalfWidth = 3.0`) | Var — `Main.unity`, `SetupGameFactory.cs`, yeni `CameraFramer.cs` | T-510 (revize), T-512 | 🟢 Uygulandı |
