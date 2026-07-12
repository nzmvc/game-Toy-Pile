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

## 🛠️ Nasıl Güncellenir?
Bu dosya projedeki tüm agentlar ve insan geliştirici (Nazım) tarafından ortak bir "Single Source of Truth" olarak güncellenir. Bir görev tamamlandığında `⬜ TODO` işareti `✅ DONE` olarak değiştirilir ve altına tamamlanma tarihi yazılır.
