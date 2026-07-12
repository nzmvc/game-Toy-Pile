# Toy Pile — Geliştirme Akışı ve Hat Durumu

**Son güncelleme:** 2026-07-13
**Proje:** Toy Pile (Satisfying Tap-Triple-Match)
**Fabrika modeli (M0–M8 tanımları, ajanlar, eşikler):** `GameFactory/GAME_FACTORY.md`
(bu dosyada tekrar anlatılmaz — çelişki olursa GameFactory esastır)

⚠️ **Hat durdu:** Cihaz testinde tasarım "basit ama kullanışsız" bulundu (Nazım).
M6 bütçe onayına geçilmeden önce 04-GDD/05-GAME_MECHANICS/09-SCREEN_DESIGN
revizyondan geçecek. Detay: `GameFactory/CONTEXT.md` § Aktif konu.

---

## 1. Hat durumu

```mermaid
flowchart LR
    M0["M0<br/>Şasi"] --> M5
    M1["M1<br/>Radar"] --> M2["M2<br/>Seçim"]
    M2 --> M3["M3<br/>GDD"]
    M3 --> M4["M4<br/>Görsel"]
    M3 --> M5["M5<br/>Kod"]
    M4 --> M5
    M5 --> M6["M6<br/>Pazarlanabilirlik"]
    M6 --> M7["M7<br/>Veri & İnfaz"]
    M7 --> M8["M8<br/>ASO & Yayın"]

    style M0 fill:#4CAF50,color:#fff
    style M1 fill:#4CAF50,color:#fff
    style M2 fill:#4CAF50,color:#fff
    style M3 fill:#FFC107,color:#000
    style M4 fill:#FFC107,color:#000
    style M5 fill:#4CAF50,color:#fff
    style M6 fill:#FFC107,color:#000
    style M7 fill:#f44336,color:#fff
    style M8 fill:#f44336,color:#fff
```

🟢 tamam · 🟡 devam · 🔴 başlamadı — kaynak: [14-BACKLOG.md](14-BACKLOG.md)

```
M0 ✅ → M1 ✅ → M2 ✅ → M3 🔴 → M4 🟡 → M5 ✅ → M6 🟡 → M7 🔴 → M8 🔴
Şasi     Radar   Seçim   GDD    Görsel   Kod     CPI    Karar   Yayın
                          ↑        ↑                ↑
                   tasarım      T-203        T-301/302 tamam;
                   revizyonu    partikül     T-303 + bütçe onayı
                   bekliyor     devam        tasarım revizyonuna bağlı
```

M3 geriye 🔴 çekildi: kod/kreatif hazır ama tasarımın kendisi cihaz testinde
beğenilmedi — revizyon önce M3'ten (GDD/mekanik) geçecek, sonra M4/M5'e yansıyacak.

## 2. Makine × doküman eşlemesi

| Makine | Durum | İlgili dokümanlar | Kalan işler |
|---|---|---|---|
| M0 Şasi | 🟢 | [01-ARCHITECTURE](01-ARCHITECTURE.md) · [02-EVENT_SCHEMA](02-EVENT_SCHEMA.md) · [03-NEW_GAME_FROM_CHASSIS](03-NEW_GAME_FROM_CHASSIS.md) | — |
| M1 Radar · M2 Seçim | 🟢 | GameFactory `docs/strategy/` | — (Toy Pile 53/70 override ile geçti) |
| M3 GDD | 🔴 (revizyonda) | [04-GDD](04-GDD.md) · [05-GAME_MECHANICS](05-GAME_MECHANICS.md) · [06-LEVELGEN](06-LEVELGEN.md) · [07-SCORING_AND_ECONOMY](07-SCORING_AND_ECONOMY.md) | Tasarım yönü netleşmeli (T-501) |
| M4 Görsel | 🟡 | [08-SCREEN_FLOW](08-SCREEN_FLOW.md) · [09-SCREEN_DESIGN](09-SCREEN_DESIGN.md) · [10-JUICE_GUIDE](10-JUICE_GUIDE.md) | T-203 partikül prefabları + revizyon sonrası olası ekran değişikliği |
| M5 Kod | ✅ | [11-MOBILE_TEST_GUIDE](11-MOBILE_TEST_GUIDE.md) | Game feel ince ayarı tamam (T-204/205); revizyon sonrası T-5xx görevleri gelecek |
| M6 Pazarlanabilirlik | 🟡 | [12-CPI_TEST_PLAN](12-CPI_TEST_PLAN.md) | Kreatif hazır (T-301/302); T-303 + bütçe onayı **tasarım revizyonu bitmeden başlamaz** |
| M7 Veri & İnfaz | 🔴 | [13-QA](13-QA.md) | M6 verisi gerekli |
| M8 ASO & Yayın | 🔴 | [15-RELEASE_CHECKLIST](15-RELEASE_CHECKLIST.md) | Yalnız BÜYÜT kararı sonrası |

Genel iş listesi ve görev ID'leri: [14-BACKLOG](14-BACKLOG.md)

## 3. Paralel iş matrisi

| İş A | İş B | Paralel? | Not |
|---|---|---|---|
| Partikül tasarımı (M4/T-203) | Pitch/game feel testi (M5/T-204-205) | ✅ | |
| Asset/juice işleri | Kreatif/kampanya hazırlığı (M6) | ⚠️ Kısmen | Video kaydı game feel onayından **sonra** |
| Game feel testi | CPI kreatifi kaydı | ❌ | Video gerçek oynanıştan olmalı |
| CPI testi (M6) | Karar (M7) | ❌ | Veri gerekli |

## 4. Sıradaki insan kapısı

⛔ **Tasarım revizyon yönü** — Nazım cihazda oynadı, mevcut tasarımı "kullanışsız"
buldu. GDD/mekanik/ekran hangi yönde değişecek netleşmeden M6 devam etmez
(kreatif ve bütçe hazır ama boşa harcanmasın diye bekletiliyor).
Detay: GameFactory `CONTEXT.md` § Aktif konu.
