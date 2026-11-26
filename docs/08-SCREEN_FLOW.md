# Toy Pile — Ekran Akışı ve UI Haritası

Bu doküman, oyundaki tüm ekranları, kullanıcı aksiyonlarını, geçiş kurallarını ve reklam entegrasyon noktalarını belgelemektedir.

**Kod Senkron Durumu:** 🟢 Senkron

---

## 1. Ekran Geçiş Diyagramı

```mermaid
stateDiagram-v2
    [*] --> Boot
    Boot --> MainMenu : Servisler hazır & sahne yüklü

    MainMenu --> Playing : Play butonuna basıldı
    MainMenu --> Settings : Ayarlar butonuna basıldı

    Playing --> LevelEnd_Win : Yığın + bar boşaldı (LevelCompletedEvent)
    Playing --> LevelEnd_Fail : Bar 7/7 doldu (LevelFailedEvent)

    LevelEnd_Win --> Playing : Next Level (interstitial kontrolü sonrası)
    LevelEnd_Win --> Playing : 2x Reward (rewarded izlendikten sonra next)

    LevelEnd_Fail --> Playing : Devam Et (+1 slot, rewarded izlendi)
    LevelEnd_Fail --> Playing : Retry (seviyeyi baştan)
    LevelEnd_Fail --> MainMenu : Ana Menüye Dön

    Settings --> MainMenu : Kapat butonu
    Settings --> Browser : Gizlilik Politikası linki
```

---

## 2. Ekran Detayları

### 2.1 Boot (Açılış)

| Öğe | Detay |
|-----|-------|
| **Görünürlük** | Tüm paneller gizli |
| **İşlem** | Analytics, SaveSystem, Ads init |
| **Süre** | ~1–2 sn |
| **Geçiş** | Otomatik → MainMenu |
| **Kullanıcı aksiyonu** | Yok |

> v2'de GDPR/ATT consent akışı bu aşamaya eklenecek.

---

### 2.2 MainMenu (Ana Menü)

```
┌──────────────────────────────┐
│                              │
│        🔥 Streak: 5         │
│                              │
│                              │
│      ┌──────────────┐       │
│      │    ▶ PLAY     │       │
│      └──────────────┘       │
│                              │
│              ⚙️              │
│                              │
└──────────────────────────────┘
```

| UI Elemanı | Tür | Davranış |
|------------|-----|----------|
| **Streak sayacı** | TextMeshProUGUI | `PlayerPrefs["WinStreak"]` değerini gösterir |
| **Play butonu** | Button | `RequestStartGameEvent` yayınlar → Playing durumuna geçiş |
| **Ayarlar ikonu** | Button | Settings panelini açar |

**Kullanıcı aksiyonları:**
1. ▶ Play → Oyun başlar
2. ⚙ Ayarlar → Settings paneli açılır

---

### 2.3 Gameplay HUD (Oyun İçi Arayüz)

```
┌──────────────────────────────┐
│  Level 12        ██████░░░░  │
│                              │
│                              │
│    ┌──────────────────┐      │
│    │  3D Fizik Kutusu  │     │
│    │  (Yığılmış objeler)│    │
│    │                    │    │
│    └──────────────────┘      │
│                              │
│  [🔀 Shuffle]  [+1 Slot]    │
│                              │
│  ┌─┬─┬─┬─┬─┬─┬─┐           │
│  │🟡│🟡│🟢│🔵│ │ │ │ ← TileBar│
│  └─┴─┴─┴─┴─┴─┴─┘           │
└──────────────────────────────┘
```

| UI Elemanı | Tür | Davranış |
|------------|-----|----------|
| **Level No** | TextMeshProUGUI | `"Level {currentLevelId}"` |
| **Progress Bar** | Slider | 0→1, her pop'ta güncellenir |
| **Shuffle butonu** | Button | Rewarded reklam → yığını karıştır |
| **+1 Slot butonu** | Button | Rewarded reklam → bar 7→8 slot (1 kez) |
| **TileBar** | 7 slot Transform | Toplanan objelerin beklediği alan |
| **3D Fizik kutusu** | Sahne objesi | Objelerin yığıldığı fizik alanı |

**Kullanıcı aksiyonları:**
1. **Objeye dokun** → Obje seçilir ve bara uçar
2. **Shuffle** → Rewarded izle → yığın karışır
3. **+1 Slot** → Rewarded izle → bar genişler

---

### 2.4 Win Ekranı

```
┌──────────────────────────────┐
│                              │
│          🎉 WIN! 🎉          │
│                              │
│        +12 Coins ↑↑         │
│     (count-up animasyonu)    │
│                              │
│   ┌──────────────────┐      │
│   │   🎬 2x Reward    │      │
│   └──────────────────┘      │
│                              │
│   ┌──────────────────┐      │
│   │    ▶ Next Level   │      │
│   └──────────────────┘      │
│                              │
└──────────────────────────────┘
```

| UI Elemanı | Tür | Davranış |
|------------|-----|----------|
| **Coin sayacı** | TextMeshProUGUI | `score/10` → count-up (1 sn) |
| **2x Reward** | Button | Rewarded reklam → coin ×2 (1 kez) |
| **Next Level** | Button | Interstitial kontrol → sonraki seviye |

**Reklam akışı (Next Level):**
```
Son interstitial zamanı kontrol et
  → Elapsed >= 30 sn? → Interstitial göster → Sonraki seviye
  → Elapsed < 30 sn? → Direkt sonraki seviye
```

**Kullanıcı aksiyonları:**
1. **2x Reward** → Rewarded izle → coin iki katı
2. **Next Level** → (interstitial olabilir) → sonraki seviye başlar

---

### 2.5 Fail Ekranı

```
┌──────────────────────────────┐
│                              │
│         💀 FAIL 💀           │
│                              │
│   ┌──────────────────┐      │
│   │ 🎬 +1 Slot Devam  │      │
│   └──────────────────┘      │
│                              │
│   ┌──────────────────┐      │
│   │    🔄 Retry       │      │
│   └──────────────────┘      │
│                              │
└──────────────────────────────┘
```

| UI Elemanı | Tür | Davranış |
|------------|-----|----------|
| **+1 Slot Devam** | Button | Rewarded → bar 8'e genişler, Playing durumuna dön |
| **Retry** | Button | Aynı seviyeyi baştan başlat |

**Kullanıcı aksiyonları:**
1. **Devam Et** → Rewarded izle → +1 slot ile kaldığı yerden devam
2. **Retry** → Seviye sıfırdan başlar

---

### 2.6 Settings (Ayarlar)

```
┌──────────────────────────────┐
│         ⚙ Ayarlar            │
│                              │
│   Ses          [████████]   │
│   Titreşim     [████████]   │
│                              │
│   🔗 Gizlilik Politikası    │
│                              │
│   ┌──────────────────┐      │
│   │      ✖ Kapat      │      │
│   └──────────────────┘      │
└──────────────────────────────┘
```

| UI Elemanı | Tür | Davranış |
|------------|-----|----------|
| **Ses Toggle** | Toggle | `PlayerPrefs["SoundEnabled"]` → 0/1 |
| **Titreşim Toggle** | Toggle | `PlayerPrefs["HapticsEnabled"]` → 0/1 |
| **Gizlilik Politikası** | Button/Link | `Application.OpenURL(...)` → browser |
| **Kapat** | Button | Settings panelini gizle |

---

## 3. Reklam Entegrasyon Noktaları

| Ekran | Placement ID | Reklam Tipi | Tetikleyici |
|-------|-------------|-------------|-------------|
| Gameplay HUD | `shuffle_booster` | Rewarded | Shuffle butonuna tıklama |
| Gameplay HUD | `add_slot_booster` | Rewarded | +1 Slot butonuna tıklama |
| Win | `win_2x_reward` | Rewarded | 2x Reward butonuna tıklama |
| Win → Next | `level_end` | Interstitial | Next Level butonu (freq cap'le) |
| Fail | `continue_fail_booster` | Rewarded | Devam Et butonuna tıklama |

**Frequency Capping (Interstitial):**
- Minimum aralık: `GameConfig.interstitialFrequencyCap` = 30 sn
- Son gösterim zamanı `_lastInterstitialTime` ile takip edilir

---

## 4. EventBus Bağlantıları

| Event | Yayınlayan | Dinleyen | Etki |
|-------|-----------|---------|------|
| `GameStateChangedEvent` | GameManager | UIManager | Panel görünürlüklerini günceller |
| `LevelProgressChangedEvent` | TileMatchMechanic | UIManager | Progress bar günceller |
| `LevelCompletedEvent` | TileMatchMechanic | UIManager, GameManager | Win panel açılır |
| `LevelFailedEvent` | TileMatchMechanic | UIManager, GameManager | Fail panel açılır |
| `RequestStartGameEvent` | UIManager | GameManager | Oyun başlatma isteği |
| `RequestShuffleEvent` | UIManager | TileMatchMechanic | Yığını karıştır |
| `RequestExpandSlotsEvent` | UIManager | TileMatchMechanic | Bar slotunu genişlet |

---

## 5. Değişiklik Geçmişi
*Yalnız kodu zaten yazılmış bir bölüm değişince satır ekle. Kod Etkisi "Var" ise `14-BACKLOG.md` → Tasarım Senkron Görevleri'ne T-5xx aç, rozeti 🔴/🟡 yap.*

| Tarih | Değişen bölüm | Özet | Kod Etkisi | Backlog | Durum |
|---|---|---|---|---|---|
| 2026-07-13 | §2.3/§2.4/§2.5 | Rewarded booster butonlarına reklam göstergesi "▶" rozetleri child-object olarak eklenmesi planlandı | Var — Unity prefab değişikliği | T-505 | 🟢 Uygulandı |

---

*Bu doküman [UIManager.cs](../Assets/_Chassis/UI/Scripts/UIManager.cs) ile senkrondur.*
