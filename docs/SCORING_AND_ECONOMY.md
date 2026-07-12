# Toy Pile — Puan ve Ekonomi Sistemi

Bu doküman, oyundaki puan hesaplama, coin ekonomisi, streak sistemi ve ödül mekanizmalarını detaylandırır.

---

## 1. Puan (Score) Sistemi

### 1.1 Puan Kaynakları

| Eylem | Puan | Kaynak | Not |
|-------|------|--------|-----|
| 3'lü eşleşme (pop) | **+100** | `GameConfig.matchScore` | Her pop sabit puan |

> v1'de puan yalnızca eşleşme ile kazanılır. Kombo çarpanı, zaman bonusu gibi mekanikler v2 adayıdır.

### 1.2 Skor Akışı

```mermaid
graph LR
    A["Pop! (3'lü eşleşme)"] --> B["+100 skor"]
    B --> C["MatchPoppedEvent yayınla"]
    C --> D["Progress bar güncelle"]
    D --> E{"Yığın boş?"}
    E -- Evet --> F["Win → Skor finalize"]
    E -- Hayır --> G["Devam"]
```

### 1.3 Seviye Sonu Skor Özeti

`LevelResult` struct'ı şu bilgileri taşır:

| Alan | Tip | Açıklama |
|------|-----|----------|
| `levelId` | int | Seviye numarası |
| `isSuccess` | bool | Win/Fail |
| `movesCount` | int | Toplam hamle sayısı |
| `score` | int | Toplanan toplam puan |
| `duration` | float | Seviye süresi (saniye) |
| `failReason` | string | Fail nedeni (ör: `board_full`) |

---

## 2. Coin Ekonomisi

### 2.1 Coin Kazanma

| Kaynak | Formül | Örnek |
|--------|--------|-------|
| Seviye tamamlama | `coins = score / 10` | 500 skor → 50 coin |
| 2x Reward (rewarded) | `coins × 2` | 50 → 100 coin |

### 2.2 Coin Gösterimi

Win ekranında **count-up animasyonu** ile gösterilir:
- Süre: 1.0 sn
- Interpolasyon: Linear (0 → targetCoins)
- Format: `"+{coins} Coins"`

### 2.3 Coin Harcama Alanları (v1 Durumu)

| Harcama | Durum | Not |
|---------|-------|-----|
| Shop/Market | ❌ v2 işi | Henüz uygulanmadı |
| Booster satın alma | ❌ v2 işi | Booster'lar şu an rewarded reklam ile |
| Karakter/tema açma | ❌ v2 işi | Cosmetic system planlanmamış |

> v1'de coin biriktirilir ama harcanmaz. Bu, oyuncuda "biriktirme motivasyonu" oluşturur (Zeigarnik etkisi). Harcama sistemi v2'de ekonomi dengesiyle birlikte tasarlanacak.

---

## 3. Win Streak (Seri Galibiyet) Sistemi

### 3.1 Mekanizma

| Olay | Etki |
|------|------|
| Level Win | `WinStreak += 1` |
| Level Fail | `WinStreak = 0` |

### 3.2 Saklama

`PlayerPrefs["WinStreak"]` ile persist edilir.

### 3.3 Görüntüleme

MainMenu ekranında `"Streak: {value}"` formatında gösterilir.

### 3.4 Psikolojik Amaç

- **Kayıp korkusu (loss aversion):** Streak'i kaybetmemek için oyuncu daha dikkatli oynar.
- **Zeigarnik etkisi:** "Streak'imi devam ettirmeliyim" hissi D1 dönüş oranını artırır.
- **Near-miss ile sinerjisi:** 6/7 bar doluyken oyuncu streak'i düşünür → gerilim artar → rewarded reklam dönüşümü yükselir.

> v2'de streak ödül sistemi eklenebilir (ör: 5 streak = özel partikül, 10 streak = bonus coin).

---

## 4. Ödül Hesaplama Tablosu

### Senaryo: 6 tür × 3 obje = 18 objeli seviye

| Adım | Hamle | Pop | Skor | Coin |
|------|-------|-----|------|------|
| İlk eşleşme | 3 | 1 | 100 | — |
| İkinci eşleşme | 6 | 2 | 200 | — |
| ... | ... | ... | ... | — |
| Altıncı eşleşme (son) | 18 | 6 | 600 | — |
| **Seviye sonu** | — | — | **600** | **60** |
| 2x Reward ile | — | — | — | **120** |

### Senaryo: 7 tür × 3 obje = 21 objeli seviye

| Toplam Pop | Toplam Skor | Coin | 2x Coin |
|-----------|-------------|------|---------|
| 7 | 700 | 70 | 140 |

### Senaryo: 10 tür × 3 obje = 30 objeli seviye (zor)

| Toplam Pop | Toplam Skor | Coin | 2x Coin |
|-----------|-------------|------|---------|
| 10 | 1000 | 100 | 200 |

---

## 5. Ekonomi Dengesi Parametreleri

Tüm dengeleme değerleri `GameConfig` ScriptableObject'te tutulur. Koda sabit gömülmez.

| Parametre | Şu Anki Değer | Dosya |
|-----------|---------------|-------|
| `matchScore` | 100 | GameConfig |
| Coin dönüşüm oranı | score / 10 | UIManager (hardcoded — v2'de config'e taşınmalı) |
| `maxBarSlots` | 7 | GameConfig |
| Genişletilmiş slot | 8 | UIManager (hardcoded) |

> [!NOTE]
> `coinConversionRate` ve `expandedSlotCount` değerleri şu an kodda sabit. v2'de `GameConfig`'e taşınması önerilir.

---

## 6. Monetizasyon ve Ekonomi İlişkisi

```mermaid
graph TD
    A["Oyuncu seviye tamamlar"] --> B["Skor hesaplanır"]
    B --> C["Coin = Skor / 10"]
    C --> D{"2x Reward izledi mi?"}
    D -- Evet --> E["Coin × 2"]
    D -- Hayır --> F["Normal coin"]
    E --> G["Coin birikir (v1'de harcanmaz)"]
    F --> G
    G --> H["Streak artar"]
    H --> I["Streak MainMenu'de gösterilir"]
    I --> J["Oyuncu tekrar oynamaya motive olur"]
```

**Rewarded Reklam ↔ Ekonomi Bağlantıları:**

| Placement | Ekonomik Etki |
|-----------|---------------|
| `win_2x_reward` | Coin × 2 |
| `shuffle_booster` | Dolaylı (seviyeyi kazanma şansı artar) |
| `add_slot_booster` | Dolaylı (fail'den kurtulma) |
| `continue_fail_booster` | Dolaylı (streak korunur + seviye devam) |

---

*Bu doküman [GameConfig.cs](file:///Users/nazimavci/dev/GitHub/game-toy-pile/Assets/_Chassis/Core/Model/GameConfig.cs) ve [UIManager.cs](file:///Users/nazimavci/dev/GitHub/game-toy-pile/Assets/_Chassis/UI/Scripts/UIManager.cs) ile tutarlıdır.*
