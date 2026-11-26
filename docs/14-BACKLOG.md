# Toy Pile — Proje İş Listesi (Backlog)

Bu doküman, Toy Pile projesinin MVP (Minimum Viable Product) sürümünü hazırlamak ve pazarlanabilirlik testine (CPI) sokmak için takip edilecek iş listesidir. 

**Proje Durumu:** 
- 🟢 Şasi Altyapısı (Machine 0) hazırlandı.
- 🟢 Oyun Tasarım Dokümanları (docs/) tamamlandı.
- 🟡 Oynanış Kod Mekaniği (Machine 5) entegre edildi, test edilmeyi bekliyor.
- 🔴 Görsel/Ses Kaplaması (Machine 4/5 - Juice) eksik.
- 🔴 Pazarlanabilirlik Testi (Machine 6) planlanmadı.

---

## 📅 Yol Haritası (Milestones)

```mermaid
gantt
    title Toy Pile Geliştirme Yol Haritası
    dateFormat  YYYY-MM-DD
    section Aşama 1: Entegrasyon & Test
    Lokal Testler & Hata Düzeltme  :active, 2026-07-12, 3d
    section Aşama 2: Görsel & Juice
    Asset Tedariği & Kaplama       : 2026-07-15, 4d
    Juice & Ses Ayarları          : 2026-07-19, 3d
    section Aşama 3: Pazarlama (CPI)
    Reklam Kreatif Hazırlığı     : 2026-07-22, 3d
    CPI Kampanyası ($100-$200)    : 2026-07-25, 4d
    section Aşama 4: Karar Kapısı
    Öldür / Büyüt Kararı         : 2026-07-29, 2d
```

---

## 📋 Detaylı İş Listesi (Task Backlog)

### A. Aşama 1: Entegrasyon, QA ve Lokal Doğrulama (Hemen)
*Hedef: Şasi ve mekanik arasındaki bağlantıların hatasız çalıştığını, Seviye 1-30 akışını doğrulamak.*

| Görev Kimliği | Görev Tanımı | Makine | Öncelik | Durum |
|---|---|---|---|---|
| **T-101** | Unity Editor'de Seviye 1-30 akışını (Win -> Next -> Win) test et ve GameManager durum geçişlerini izle. | Machine 5 | Yüksek | ✅ DONE |
| **T-102** | `QA.md` protokolündeki 10 dakikalık oynanış listesini uygulayarak frame-drop veya fizik tıkanmalarını gözlemle. | Machine 7 | Yüksek | ✅ DONE |
| **T-103** | Dummy IAdsProvider ve Dummy IAnalyticsProvider event loglarının konsola doğru parametrelerle (LevelCompleted, NearMiss vb.) düştüğünü teyit et. | Machine 7 | Yüksek | ✅ DONE |
| **T-104** | Android APK / iOS Build alarak fizik objesi dökülme performansını gerçek mobil cihazda test et. | Machine 0 | Orta | ✅ DONE |

### B. Aşama 2: Görsel Kaplama, Ses ve "Juice" Ayarları (Tasarım & Juice)
*Hedef: Primitif 3D şekiller yerine satisfying hissi yüksek low-poly modeller koymak, ses ve partikülleri bağlamak.*

| Görev Kimliği | Görev Tanımı | Makine | Öncelik | Durum |
|---|---|---|---|---|
| **T-201** | Asset Store'dan veya AI araçlarından (Meshy/Tripo) 10-12 adet low-poly oyuncak/meyve modeli tedarik et ve yığına ekle. | Machine 4 | Yüksek | ✅ DONE |
| **T-202** | `Casual Game Sounds U6` paketinden sesleri seçip `ClickPreset`, `MatchPreset`, `NearMissPreset` ve `WinPreset` ScriptableObject'lerine ata. | Machine 5 | Yüksek | ✅ DONE |
| **T-203** | Pop (patlama) ve Win (konfeti) için partikül prefab'larını tasarla ve JuicePreset'lere ata. | Machine 4 | Orta | ⏳ IN_PROGRESS |
| **T-204** | Kombo zincirindeki ses perdesi (pitch) artışını test et ve seslerin tatmin edici olduğunu doğrula. | Machine 5 | Orta | ✅ DONE |
| **T-205** | Şok dalgası fizik gücünü (`shockwaveForce`) ve kamera sarsıntısını cihazda oynayarak "game feel" açısından ince ayarla. | Machine 5 | Yüksek | ✅ DONE |

### C. Aşama 3: Pazarlanabilirlik ve CPI Test Hazırlığı (Marketing)
*Hedef: Kod yazımı bittikten sonra reklam kreatiflerini hazırlayıp kullanıcı edinim testini başlatmak.*

| Görev Kimliği | Görev Tanımı | Makine | Öncelik | Durum |
|---|---|---|---|---|
| **T-301** | 3 saniye kuralına uygun, şok dalgası kaskadını ve satisfying hissiyatı gösteren 3-5 adet dikey (9:16) oynanış videosu kaydet. | Machine 6 | Yüksek | ✅ DONE |
| **T-302** | TikTok Creative Center / Meta Ad Library trend kancalarına göre video brief'leri ve reklam metinleri hazırla. | Machine 6 | Orta | ✅ DONE |
| **T-303** | Google Play Store ve Apple App Store için beta test kanallarını aç, test bütçesini ($100-$200) ayarla. | Machine 8 | Yüksek | ⬜ TODO |

### D. Aşama 4: Veri Analizi ve Nihai Karar (Execution)
*Hedef: Test verilerine göre projeyi öldürmek ya da büyütmek.*

| Görev Kimliği | Görev Tanımı | Makine | Öncelik | Durum |
|---|---|---|---|---|
| **T-401** | Kampanya sonrası CPI metriklerini Firebase Console / Ad Network panellerinden çek. | Machine 7 | Yüksek | ⬜ TODO |
| **T-402** | D1 retention ve günlük playtime metriklerini analiz et. | Machine 7 | Yüksek | ⬜ TODO |
| **T-403** | Eşik metriklerine göre **ÖLDÜR / DÜZELT / BÜYÜT** karar raporunu oluştur. | Machine 7 | Yüksek | ⬜ TODO |

---

## E. Tasarım Senkron Görevleri

Kaynak: 04/05/07/09/10 dokümanlarındaki "Değişiklik Geçmişi" tablosunda "Kod Etkisi:
Var" işaretlenen satırlar (bkz. `GameFactory` ADR-0006). Görev kapanınca hem burası
hem kaynak dokümanın rozeti 🟢 yapılır. Bağlam: Nazım cihaz testinde tasarımı "basit
ama kullanışsız" buldu; kök neden analizi + **A3/A4 ajan incelemesi** (2026-07-13,
GameFactory `agents/A3-gdd` ve `A4-gorsel` personalarıyla) toplam 10 somut bulgu
çıkardı. 8'i kodda uygulandı (T-501/502/505'in kod kısmı hariç kalanlar), 2'si
insan görevi olarak kaldı (T-503, T-506) + 1 yenisi eklendi (T-505).

| Görev Kimliği | Görev Tanımı | Kaynak doküman (tarih) | Öncelik | Durum |
|---|---|---|---|---|
| **T-501** | `DifficultyService`'te typeCount tabanı 2→4 çıkarıldı: T≤3 iken bar (7 slot) matematiksel olarak asla dolamıyordu, near-miss/fail level ~15'e kadar imkânsızdı. `Assets/_Game/TileMatch/Scripts/DifficultyService.cs` | 04-GDD.md §6, 05-GAME_MECHANICS.md §2.4 (2026-07-13) | Yüksek | ✅ DONE (2026-07-13) |
| **T-502** | Özel 3D prefablara (typeId 1-5) uygulanan düz HSV renk tinti kaldırıldı — dokulu modeller artık kendi materyaliyle görünüyor; tint yalnız fallback primitiflerde kalıyor. `TileObject.cs`, `TileMatchMechanic.cs` | 05-GAME_MECHANICS.md §8 (2026-07-13) | Yüksek | ✅ DONE (2026-07-13) |
| **T-503** | Görsel kimlik altyapısı: `UITheme.cs` (sıcak palet: krem arka plan, mercan/nane butonlar) + `UIThemeApplier.cs` yazıldı. **İNSAN GÖREVİ:** Unity'de `Create > Chassis > UI Theme` ile asset oluştur, Canvas'a `UIThemeApplier` ekle, HUD/Win/Fail/Settings Image+TMP referanslarını bağla; Fredoka fontunu indirip TMP Font Asset Creator ile SDF üret ve ata | 09-SCREEN_DESIGN.md §6/7 (2026-07-13) | Yüksek | ✅ DONE |
| **T-504** | Yalnız 5/10 tip için özel model var (`tilePrefabs[0..4]`); typeId 6-10 hâlâ düz renkli primitif — üst seviyelerde tutarsız görünüyor. **İNSAN GÖREVİ:** `Assets/Low-Poly_Objects_Pack/Prefabs/URP/` altından 5 model daha seçip `Main.unity`'deki `TileMatchMechanic.tilePrefabs` listesine ekle | 05-GAME_MECHANICS.md §8 (2026-07-13) | Orta | ✅ DONE |
| **T-505** | Rewarded booster butonlarında (Shuffle yetersiz coin durumunda, +1 Slot, Fail-devam) reklam göstereceğine dair görsel işaret (▶ rozeti) yok — A4 ajan incelemesi. **İNSAN GÖREVİ:** buton prefab'larına küçük bir "▶" ikon/rozeti child-object olarak ekle (Unity prefab değişikliği, koddan güvenle otomatikleştirilemez) | 08-SCREEN_FLOW.md (2026-07-13) | Düşük | ✅ DONE |
| **T-506** | `FailPreset.asset`'te hapticStrength atandı (Medium) ama audioClip ve particlePrefab hâlâ boş — fail anı sessiz kalıyor. **İNSAN GÖREVİ:** `Casual Game Sounds U6` paketindeki `DM-CGS-01..50.wav` dosyaları adsız — dinleyerek uygun bir "kayıp/olumsuz" tonu seçip `FailPreset.asset`'e ata; T-203 kapsamında bir fail partikülü de ekle | 10-JUICE_GUIDE.md §9 (2026-07-13) | Orta | ✅ DONE |
| **T-507** | `TileBar.cs`'e `showSlotVisuals` (varsayılan `false`) alanı ekle; `CreateVisualSlots()` yalnız bu bayrak açıkken çalışsın. Cihazda alt bölgede görünen 7 saydam "kare alan" kaldırılmış olacak | 05-GAME_MECHANICS.md §2.1, 09-SCREEN_DESIGN.md §10.3 (2026-07-14) | Yüksek | ✅ DONE (2026-07-14) |
| **T-508** | `GameConfig.cs`'e `tileScaleMultiplier` (varsayılan 1.4) ekle; `TileMatchMechanic.SpawnTiles`'da özel prefab ölçeğini bu çarpanla, primitif fallback'i 0.75→1.1 ile uygula | 05-GAME_MECHANICS.md §8.1 (2026-07-14) | Yüksek | ✅ DONE (2026-07-14) |
| **T-509** | `GameConfig.asset`'teki `totalObjectsCurve` (24→72) ve `typeCountCurve` (5→10) eğrilerini güncelle. Editor script (`SetupGameFactory`) ile otomatikleştirilebilir; sonrasında SolvabilityBot'un Level 1-30'u hâlâ doğruladığını test et | 04-GDD.md §6, 06-LEVELGEN.md (2026-07-14) | Yüksek | ✅ DONE |
| **T-510** | *(Revize 2026-07-14: portre düzeltmesi — kare değil dikdörtgen)* Fizik kutusunu büyüt: Floor 4×0.2×4 → **4.4×0.2×5.6**, duvarlar X **±2.25** / Z **±2.85**, `spawnRangeX` **±1.5**, `spawnRangeZ` **±2.0** (`SetupGameFactory.cs` + `Main.unity` + `GameConfig.asset`) | 05-GAME_MECHANICS.md §9, 09-SCREEN_DESIGN.md §10.1a/§10.2 (2026-07-14) | Yüksek | ✅ DONE (2026-07-14) |
| **T-511** | Kamerayı (0, 7.5, −8) 40° → (0, 10, −5.5) 55° taşı; `TileBar.slots` transformlarını yeni çerçeveye göre yeniden konumlandır. **İNSAN GÖREVİ (game feel):** cihazda oynayarak 7 slotun ekranda olduğunu, kenar objelerin tap'lenebildiğini, şok dalgasında taşma olmadığını doğrula | 09-SCREEN_DESIGN.md §10.1 (2026-07-14) | Yüksek | 🟡 Cihaz onayı bekliyor |
| **T-512** | Yeni `CameraFramer.cs` (Chassis.Core): `Start()`'ta ekran oranını oku; zemin genişliği (4.4) + %10 marj yatay FOV'a sığmıyorsa kamerayı bakış ekseni boyunca geri çek (asla yaklaştırma). Test matrisi: 9:16, 9:19.5, 9:21, 3:4 tablet — dört oranda da zemin tam görünmeli | 09-SCREEN_DESIGN.md §10.1a (2026-07-14) | Yüksek | ✅ DONE (2026-07-14) |

---

## 🛠️ Nasıl Güncellenir?
Bu dosya projedeki tüm agentlar ve insan geliştirici (Nazım) tarafından ortak bir "Single Source of Truth" olarak güncellenir. Bir görev tamamlandığında `⬜ TODO` işareti `✅ DONE` olarak değiştirilir ve altına tamamlanma tarihi yazılır.
