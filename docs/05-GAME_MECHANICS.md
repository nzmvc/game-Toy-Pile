# Toy Pile — Oyun Mekaniği Detay Referansı

Bu doküman, Toy Pile'ın oyun mekaniğini, her etkileşimin teknik detayını ve parametrelerini kodla tutarlı biçimde açıklar.

**Kod Senkron Durumu:** 🟡 Kısmi — §2.4/§6 (tür sayısı alt sınırı) ve §8 (renk/tint
mantığı) kodda güncellendi; §8'deki eksik model kapsamı (T-504) insan işi

---

## 1. Obje Seçimi ve Toplama

### 1.1 Raycast Input

Oyuncu ekrana dokunduğunda (`Input.GetMouseButtonDown(0)`), ana kameradan bir raycast atılır:

```
Dokunma → Camera.main.ScreenPointToRay → Physics.Raycast → TileObject.Collect()
```

| Adım | Detay |
|------|-------|
| Tetikleyici | Tek parmak tap |
| Raycast | Ana kameradan, dokunma pozisyonuna |
| Hedef | `TileObject` bileşeni olan collider |
| Koşul | `tile.IsCollected == false` |

### 1.2 Toplama Süreci

1. `TileObject.IsCollected = true` → fizik devre dışı (`Rigidbody.isKinematic = true`)
2. Collider kapatılır
3. `TrailRenderer` oluşturulur (objenin kendi renginde)
4. Obje, eğrisel uçuş animasyonuyla (cubic ease-out) bar slotuna uçar

**Uçuş süresi:** `GameConfig.tileFlyDuration` = 0.35 sn

---

## 2. Toplama Barı (TileBar) Sistemi

### 2.1 Slot Yapısı

| Parametre | Varsayılan | Kaynak |
|-----------|-----------|--------|
| Toplam slot | 7 | `GameConfig.maxBarSlots` |
| Genişletilmiş slot | 8 | Booster ile (geçici) |

### 2.2 Yerleştirme Algoritması

Yeni obje bara eklenirken **aynı tipteki objelerin yanına** sıralanır:

```
GetInsertIndex(typeId):
  1. Barda aynı typeId'ye sahip son objeyi bul
  2. Ondan sonraki pozisyona ekle
  3. Aynı tip yoksa → sona ekle
```

Bu sıralama, oyuncunun bilinçli olarak "2 tane var, 3. olacak" tahminini yapmasını sağlar.

### 2.3 Eşleşme Kontrolü (Match-3)

Her obje eklendikten sonra bar taranır:

```
CheckMatches():
  for i = 0 to activeTiles.Count - 3:
    if tiles[i].TypeId == tiles[i+1].TypeId == tiles[i+2].TypeId:
      → POP! (3 obje barda silinir)
```

- **Tek seferde 1 eşleşme** kontrol edilir
- Eşleşme bulunursa 3 obje bardan kaldırılır, `OnMatchPopped` callback tetiklenir

### 2.4 Bar Durumları

| Durum | Koşul | Tepki |
|-------|-------|-------|
| Normal | slot < 6 | Obje eklenir |
| **Near-miss** | slot == 6 | Bar titrer + gerilim sesi + haptik |
| **Fail** | slot >= 7 ve eşleşme yok | Oyun kaybedilir |

**Önemli kısıt (2026-07-13'te düzeltildi):** Aynı tip bitişik sıralandığı için bar
en fazla `2 × typeCount` obje taşıyabilir eşleşmesiz (3.'sü her zaman anında pop
eder). `2 × typeCount ≥ 7` olmadan (yani typeCount < 4 iken) near-miss/fail
**hiçbir zaman gerçekleşemez** — `DifficultyService`'te typeCount tabanı artık 4
(önceden 2'ydi, level 1'de fiilen 3 üretiyordu → ilk ~15 seviye kaybedilemezdi).

---

## 3. Eşleşme Pop Mekaniği

3 obje eşleştiğinde sırasıyla:

1. **Animasyon:** Eşleşen objeler slot pozisyonlarına uçar (fly duration kadar bekle)
2. **Pop callback:** `OnMatchPopped(t1, t2, t3)` çağrılır
3. **Şok dalgası:** Pop merkezinden fiziksel impulse yayılır
4. **Juice:** Partikül + kombo ses + haptik
5. **Destroy:** Eşleşen 3 obje yok edilir
6. **Skor:** +100 puan (`GameConfig.matchScore`)
7. **EventBus:** `MatchPoppedEvent` yayınlanır
8. **İlerleme:** Progress bar güncellenir
9. **Win kontrolü:** Yığın ve bar boş mu?

---

## 4. Şok Dalgası Fiziği

Pop pozisyonundan `Physics.OverlapSphere` ile alan taraması yapılır:

| Parametre | Değer | Etki |
|-----------|-------|------|
| `shockwaveForce` | 15 | Patlama kuvveti (Newton, Impulse modu) |
| `shockwaveRadius` | 5.0 | Etki alanı yarıçapı |
| `shockwaveUpwardsModifier` | 0.5 | Objeleri hafifçe yukarı kaldırma |

```csharp
rb.AddExplosionForce(force, position, radius, upwardsModifier, ForceMode.Impulse);
```

**Oyun tasarımı amacı:**
- Yığını "canlı" tutar — her pop sonrası düzen değişir
- Alttaki gizli objeler yüzeye çıkar (değişken ödül / sürpriz)
- Reklam kreatiflerinde görsel olarak dikkat çekici (ilk 3 sn kuralı)

---

## 5. Kombo Zinciri

Ardışık eşleşmeler bir pencere içinde yapılırsa kombo sayacı artar:

```
if (Time.time - lastMatchTime < comboWindow):
    comboCount++
else:
    comboCount = 0

pitch = 1.0 + (comboCount × comboPitchStep)
pitch = min(pitch, comboMaxPitch)
```

| Kombo | Pitch | Ses Etkisi |
|-------|-------|-----------|
| 0 (ilk pop) | 1.00 | Normal |
| 1 | 1.08 | Hafif tiz |
| 2 | 1.16 | Daha tiz |
| 3 | 1.24 | Yükseliyor |
| ... | ... | ... |
| Max | 1.50 | Tavan |

**Reset koşulu:** 2 sn içinde yeni eşleşme yapılmazsa kombo sıfırlanır.

---

## 6. Near-Miss (Kıl Payı Kaybetme) Sistemi

Bar 6/7 olduğunda otomatik tetiklenir:

| Geri bildirim | Detay |
|---------------|-------|
| **Bar titremesi** | `TweenHelper.ShakePosition` (strength: 0.15, duration: 0.5 sn) |
| **Gerilim sesi** | `nearMissPreset` SFX |
| **Haptik** | Preset tanımlı haptik |
| **EventBus** | `NearMissEvent` yayınlanır |

**Psikolojik amaç:** "Son bir hamlem var, dikkatli olmalıyım" hissi → retry oranını artırır.

---

## 7. Booster Detayları

### 7.1 Shuffle (Karıştırma)

| Adım | Detay |
|------|-------|
| Tetikleyici | HUD'daki Shuffle butonu |
| Ön koşul | Rewarded reklam izlenmeli |
| İşlem | Tüm toplulanmamış objelerin pozisyonu rastgele yenilenir |
| Fizik | Rastgele rotasyon + hafif impulse (2N, rastgele yön) |

### 7.2 +1 Slot

| Adım | Detay |
|------|-------|
| Tetikleyici | HUD butonu veya Fail ekranı "Devam Et" |
| Ön koşul | Rewarded reklam izlenmeli |
| İşlem | `TileBar.ExpandMaxSlots(8)` → bar kapasitesi 7→8 |
| Süre | O seviye boyunca geçerli |
| Not | Seviye başına 1 kez kullanılabilir (buton devre dışı olur) |

---

## 8. Obje Tipleri ve Renklendirme

Obje tipleri `typeId` integer değeriyle tanımlanır. Renk, golden ratio tabanlı HSV dağılımıyla üretilir:

```csharp
float hue = (typeId * 0.1618f) % 1.0f;
Color = HSVToRGB(hue, 0.85, 0.90);
```

| typeId | Hue | Yaklaşık Renk |
|--------|-----|---------------|
| 1 | 0.162 | Sarımsı turuncu |
| 2 | 0.324 | Yeşil |
| 3 | 0.486 | Cyan/turkuaz |
| 4 | 0.647 | Mavi-mor |
| 5 | 0.809 | Pembe-kırmızı |
| 6 | 0.971 | Kırmızı |

**Geometri:** `typeId % 4` ile primitif atanır (yalnız özel prefab atanmamış tipler için):
- 0: Küp · 1: Küre · 2: Kapsül · 3: Silindir

**Tint kuralı (2026-07-13'te düzeltildi):** `TileMatchMechanic.tilePrefabs` listesinde
özel bir 3D model varsa (`typeId` 1–5, Low-Poly_Objects_Pack), HSV rengi **uygulanmaz**
— `TileObject.Setup(..., useNaturalMaterial: true)` çağrılır ve modelin kendi
materyali korunur. Düz HSV tint yalnız fallback primitiflere (küp/küre/kapsül/silindir)
uygulanır; onlarda zaten doku olmadığı için renk tek ayırt edici sinyaldir. Önceden
gerçek modeller de tintleniyordu — dokulu bir 3D objeyi düz renge boyamak "plastik/ucuz"
görünüme yol açıyordu.

> **İNSAN GÖREVİ (T-504):** Şu an yalnız 5 özel model atanmış (`tilePrefabs[0..4]`,
> typeId 1–5); ama zorluk eğrisi typeCount'u 10'a kadar çıkarıyor. typeId 6–10 hâlâ
> düz renkli primitiflere düşüyor — üst seviyelerde gerçek oyuncaklarla düz renkli
> küp/küre karışık görünür. `Assets/Low-Poly_Objects_Pack/Prefabs/URP/` altından
> 5 model daha seçip `Main.unity`'deki `TileMatchMechanic.tilePrefabs` listesine
> (Inspector'dan) eklemek gerekiyor.

---

## 9. Fizik Spawn Alanı

Objeler rastgele pozisyonlarla üretilip fizik kutusuna düşürülür:

| Eksen | Aralık | Kaynak |
|-------|--------|--------|
| X | −2.0 → +2.0 | `GameConfig.spawnRangeX` |
| Y (yükseklik) | 4.0 → 8.0 | `GameConfig.spawnRangeY` |
| Z | −2.0 → +2.0 | `GameConfig.spawnRangeZ` |

Seed: `Random.InitState(levelId)` → deterministik dağılım (aynı seviye her seferinde aynı düzeni üretir).

---

## 10. İlerleme ve Skor Hesaplama

### Level Progress
```
progress = 1.0 - (yığındaki_obje + bardaki_obje) / toplam_obje
```
Her pop sonrası güncellenir ve HUD'daki progress bar'a yansıtılır.

### Skor → Coin Dönüşümü
```
coins = score / 10
```
Win ekranında count-up animasyonuyla gösterilir (1 sn süre).

### Win Streak
- Her win'de `PlayerPrefs["WinStreak"]` +1
- Her fail'de sıfırlanır
- MainMenu'de görüntülenir

---

## 11. Değişiklik Geçmişi
*Yalnız kodu zaten yazılmış bir bölüm değişince satır ekle. Kod Etkisi "Var" ise
`14-BACKLOG.md` → Tasarım Senkron Görevleri'ne T-5xx aç, rozeti 🔴/🟡 yap.*

| Tarih | Değişen bölüm | Özet | Kod Etkisi | Backlog | Durum |
|---|---|---|---|---|---|
| 2026-07-13 | §2.4 (Bar Durumları) | T≥4 tabanı: near-miss/fail artık level 1'den gerçek | Var — `DifficultyService.cs` | T-501 | 🟢 Uygulandı |
| 2026-07-13 | §8 (Obje Tipleri) | Özel prefablarda düz renk tinti kaldırıldı, yalnız fallback primitiflerde kalıyor | Var — `TileObject.cs`, `TileMatchMechanic.cs` | T-502 | 🟢 Uygulandı |
| 2026-07-13 | §8 (Obje Tipleri) | 5/10 model kapsamı — typeId 6-10 hâlâ primitif | Var — Unity Inspector, prefab ataması | T-504 | 🔴 İnsan görevi bekliyor |

---

*Bu doküman, [04-GDD.md](04-GDD.md) ile birlikte okunmalıdır. Parametre kaynak sütunları [GameConfig.cs](../Assets/_Chassis/Core/Model/GameConfig.cs) ile tutarlıdır.*
