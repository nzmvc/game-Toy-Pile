# Toy Pile — Juice (Duyusal Geri Bildirim) Rehberi

Bu doküman, oyundaki her etkileşim anı için partikül, ses ve haptik üçlüsünün tasarım kararlarını, parametrelerini ve uygulama detaylarını belgelemektedir.

**Kod Senkron Durumu:** 🟡 Kısmi — kombo escalasyonu ve fail haptiği kodda tamam;
fail sesi/partikülü ve genel partikül prefabları (T-203) Unity'de insan işi

---

## 1. Juice Felsefesi

> **"Juice üründür"** — satisfying oyunlarda juice süs değil, ürünün ta kendisidir.

Her dokunuşta oyuncunun **gördüğü, duyduğu ve hissettiği** bir üçlü geri bildirim olmalıdır. Bu, playtime'ı doğrudan etkiler.

---

## 2. JuicePreset Mimarisi

Juice sistemi `JuicePreset` ScriptableObject'i üzerine kuruludur:

```
JuicePreset (ScriptableObject)
├── particlePrefab    → GameObject (partikül sistemi prefab'ı)
├── particleDuration  → float (havuzda geri dönmeden önceki süre)
├── audioClip         → AudioClip (ses efekti)
├── volume            → float [0–1]
└── hapticStrength    → enum { None, Light, Medium, Heavy }
```

**Çağırma API'si:**
```csharp
JuicePlayer.Instance.PlayClick(position);   // Tap anında
JuicePlayer.Instance.PlayMatch(position);   // 3'lü eşleşme pop'unda
JuicePlayer.Instance.PlayNearMiss(position); // Bar 6/7 gerilimi
JuicePlayer.Instance.PlayWin(position);     // Seviye kazanımı
JuicePlayer.Instance.ShakeCamera(strength, duration); // Şok dalgası
```

---

## 3. Etkileşim Başına Juice Tablosu

| Etkileşim | Partikül | Ses | Haptik | Tween | Ek Etki |
|-----------|----------|-----|--------|-------|---------|
| **Tap (obje seçimi)** | `clickPreset.particlePrefab` | Click SFX | Light | PunchScale (−0.2, +0.2, −0.2 / 0.15 sn) | — |
| **Uçuş (bara gidiş)** | — | — | — | Cubic ease-out coroutine | TrailRenderer (obje renginde) |
| **Pop (3'lü eşleşme)** | `matchPreset.particlePrefab` (kombo ile ölçeklenir) | Pop SFX (kombo pitch) | Medium (combo≥3'te Heavy'e yükselir) | — | Şok dalgası + Kamera shake |
| **Kombo zinciri** | Ölçek: 1.0 → 1.4x (combo 5+'ta tavan) | Pitch kademeli artar | Combo≥3: Heavy | — | pitch: 1.0 → 1.08 → 1.16... |
| **Near-miss (6/7 bar)** | `nearMissPreset.particlePrefab` | Gerilim SFX | Heavy | ShakePosition (bar, 0.15, 0.5 sn) | — |
| **Win** | `winPreset.particlePrefab` (konfeti) | Win SFX | Heavy | — | Kamera önünde konfeti |
| **Streak milestone (5'in katı)** | — | — | — | ShakeCamera (0.35, 0.35 sn — normal pop'tan güçlü) | `StreakMilestoneEvent` |
| **Fail** | `failPreset.particlePrefab` (henüz atanmadı) | `failPreset.audioClip` (henüz atanmadı) | **Medium** (2026-07-13'te 0'dan atandı) | — | Önceden tamamen sessizdi |
| **Shuffle** | — | — | — | — | Objeler havaya savrulur (fizik impulse) |
| **Şok dalgası** | — | — | — | ShakePosition (kamera) | Physics.AddExplosionForce |

---

## 4. Detaylı Parametre Tabloları

### 4.1 Tap (Squash & Stretch)

| Parametre | Değer |
|-----------|-------|
| **Tween tipi** | `TweenHelper.PunchScale` |
| **Amount** | `(-0.2, 0.2, -0.2)` → X/Z küçülür, Y büyür |
| **Süre** | 0.15 sn |
| **Eğri** | Sine (tepe ve söndürme: `sin(πt) × (1-t)`) |
| **Hissiyat** | Obje parmakla basılmış gibi "çöker" ve geri döner |

### 4.2 Uçuş Trail

| Parametre | Değer |
|-----------|-------|
| **Trail süresi** | 0.25 sn |
| **Başlangıç genişliği** | 0.2 birim |
| **Bitiş genişliği** | 0 (incelir) |
| **Renk** | Objenin kendi rengi (MaterialPropertyBlock'tan) |
| **Alpha fade** | Başlangıç rengi → Bitiş rengi (alpha 0) |
| **Varışta** | Trail kapatılır (`trail.enabled = false`) |

### 4.3 Kombo Pitch Eğrisi

| Kombo # | Pitch | Formül |
|---------|-------|--------|
| 0 | 1.00 | Temel |
| 1 | 1.08 | 1.0 + (1 × 0.08) |
| 2 | 1.16 | 1.0 + (2 × 0.08) |
| 3 | 1.24 | 1.0 + (3 × 0.08) |
| 4 | 1.32 | 1.0 + (4 × 0.08) |
| 5 | 1.40 | 1.0 + (5 × 0.08) |
| 6+ | **1.50** | Tavan (`comboMaxPitch`) |

**Reset:** Son pop'tan 2 sn (`comboWindow`) geçerse pitch 1.0'a döner.

**Ses varyasyonu (non-match):** ±5% rastgele pitch (`Random.Range(0.95f, 1.05f)`)

### 4.4 Kamera Shake

| Tetikleyici | Strength | Duration |
|-------------|----------|----------|
| Şok dalgası (pop) | 0.15 | 0.2 sn |
| Near-miss (bar) | 0.15 (bar transform) | 0.5 sn |

**Shake eğrisi:** Lineer söndürme → `currentStrength = strength × (1 - t)`, rastgele yön (`Random.insideUnitSphere`)

### 4.5 Şok Dalgası Fiziği

| Parametre | Değer | Kaynak |
|-----------|-------|--------|
| Force | 15 | `GameConfig.shockwaveForce` |
| Radius | 5.0 | `GameConfig.shockwaveRadius` |
| Upwards Modifier | 0.5 | `GameConfig.shockwaveUpwardsModifier` |
| Force Mode | Impulse | Anlık kuvvet |

---

## 5. Partikül Object Pooling

Partikül sistemleri `Instantiate/Destroy` yerine **object pool** kullanır:

```
SpawnPooledParticle(prefab, position, duration):
  1. Pool'da mevcut instance var mı? → Dequeue, pozisyonu ayarla, aktifle
  2. Yoksa → Instantiate (pool'a ilk kez ekleme)
  3. duration sonra → SetActive(false), pool'a Enqueue
```

**Amaç:** GC pressure azaltmak, frame spike'ları önlemek (özellikle çok objeli seviyelerde).

---

## 6. Audio Pool Sistemi

| Parametre | Değer |
|-----------|-------|
| Havuz boyutu | 12 AudioSource |
| Seçim | İlk boş (`!isPlaying`) olanı al |
| Tavan | Hepsi doluysa en eski (index 0) çalınır |
| PlayOnAwake | Kapalı |

---

## 7. Haptik Geri Bildirim

| Seviye | Enum | Tetikleyici |
|--------|------|-------------|
| **None** | `HapticStrength.None` | Haptik tetiklenmez |
| **Light** | `HapticStrength.Light` | Tap dokunuşu |
| **Medium** | `HapticStrength.Medium` | Eşleşme pop'u |
| **Heavy** | `HapticStrength.Heavy` | Win, near-miss, büyük etki |

**Platform kontrolü:**
- `PlayerPrefs["HapticsEnabled"]` → ayarlardan kapatılabilir
- Android/iOS: `Handheld.Vibrate()` (Heavy için)
- Editor: Yalnızca log

> v2'de `iOSHapticFeedback` native plugin ile kademeli titreşim seviyesi eklenebilir.

---

## 8. Preset Oluşturma Rehberi

Unity Editor'da yeni bir JuicePreset oluşturmak için:

1. Project penceresinde sağ tık → **Create → Chassis → Juice Preset**
2. Aşağıdaki alanları doldurun:

| Alan | Tip | Açıklama |
|------|-----|----------|
| `particlePrefab` | GameObject | Partikül sistemi prefab'ı |
| `particleDuration` | float | Partikül süresi (2.0 sn önerilir) |
| `audioClip` | AudioClip | Ses efekti dosyası |
| `volume` | float [0–1] | Ses seviyesi |
| `hapticStrength` | Enum | Titreşim şiddeti |

3. JuicePlayer'ın ilgili slot'una (clickPreset, matchPreset, nearMissPreset, winPreset) atayın.

---

## 9. Juice Kontrol Listesi (Checklist)

Bir seviye oynanırken tüm aşağıdaki hisler tetiklenmeli:

- [x] **Tap** → Obje squash-punch ile basılır
- [x] **Uçuş** → Arkasında renkli trail bırakır
- [x] **Pop** → Partikül patlaması + ses + haptik
- [x] **Kombo** → SFX pitch **+ partikül ölçeği + haptik** kademeli artar (2026-07-13: önceden yalnız ses tepki veriyordu)
- [x] **Şok dalgası** → Fiziksel impulse + mikro kamera shake
- [x] **Near-miss** → Bar titremesi + gerilim sesi + haptik
- [x] **Win** → Konfeti + zafer sesi + haptik
- [x] **Streak milestone** (5'in katı) → Güçlü kamera shake (2026-07-13 eklendi — önceden yoktu)
- [~] **Fail** → Haptik atandı (Medium); ses/partikül hâlâ boş — **İNSAN GÖREVİ (T-506)**

---

## 10. Değişiklik Geçmişi
*Yalnız kodu zaten yazılmış bir bölüm değişince satır ekle. Kod Etkisi "Var" ise
`14-BACKLOG.md` → Tasarım Senkron Görevleri'ne T-5xx aç, rozeti 🔴/🟡 yap.*

| Tarih | Değişen bölüm | Özet | Kod Etkisi | Backlog | Durum |
|---|---|---|---|---|---|
| 2026-07-13 | §3 (kombo satırı) | Kombo artık partikül ölçeği + haptik escalasyonu da tetikliyor, yalnız pitch değil (A4 ajan incelemesi) | Var — `JuicePlayer.cs` | — | 🟢 Uygulandı |
| 2026-07-13 | §9 (Fail checklist) | FailPreset hapticStrength=Medium atandı; ses/partikül hâlâ boş | Var — Unity'de asset seçimi gerekiyor | T-506 | 🔴 İnsan görevi bekliyor |
| 2026-07-13 | §3 (streak milestone) | Streak 5'in katlarında güçlü kamera shake eklendi (A3: ara kilometre taşı yoktu) | Var — `TileMatchMechanic.cs` | — | 🟢 Uygulandı |

---

*Bu doküman [JuicePlayer.cs](../Assets/_Chassis/Juice/Scripts/JuicePlayer.cs), [JuicePreset.cs](../Assets/_Chassis/Juice/Scripts/JuicePreset.cs) ve [TweenHelper.cs](../Assets/_Chassis/Juice/Scripts/TweenHelper.cs) ile tutarlıdır.*
