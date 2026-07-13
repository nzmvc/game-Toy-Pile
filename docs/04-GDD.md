# Toy Pile — Game Design Document (GDD)

**Sürüm:** v1.1 · **Tarih:** 12-13 Temmuz 2026 (A3/A4 ajan incelemesi sonrası revize)
**Tür:** Satisfying Tap-Triple-Match · **Platform:** iOS / Android (Portre)  
**Oturum hedefi:** erken seviyeler ~30-70 sn, üst seviyeler 2-4 dk · **Kontrol:** Yalnızca tap
**Kod Senkron Durumu:** 🟡 Kısmi — mekanik/ekonomi/juice düzeltmeleri kodda tamam
(§6, §9); görsel kimlik wiring + font import hâlâ Unity'de bekliyor (T-503).
Süreç: ADR-0006 (`GameFactory`)

---

## 1. Tek Cümle Tanım

> 3D fizik kutusuna yığılmış renkli objelerden aynı türden üçünü bulup dokunarak topla, kutuku tamamen boşalt.

---

## 2. Core Loop

```mermaid
graph LR
    A["👁️ Bak — Yığını tara"] --> B["👆 Tap — Aynı türden objeye dokun"]
    B --> C["✈️ Uçuş — Obje bara uçar"]
    C --> D{"3'lü tam mı?"}
    D -- Evet --> E["💥 Pop — Partikül + Ses + Haptik"]
    E --> F["🌊 Şok Dalgası — Yığın sarsılır, gizli objeler ortaya çıkar"]
    F --> G{"Yığın boş mu?"}
    G -- Hayır --> A
    G -- Evet --> H["🏆 Win"]
    D -- Hayır --> I{"Bar 7/7 mi?"}
    I -- Hayır --> A
    I -- Evet --> J["💀 Fail"]
```

### Oyuncunun Her Adımda Yaptığı

1. **Bak** → Yığındaki objeleri tarar, aynı türden olanları arar.
2. **Tap** → Hedef objeye dokunur.
3. **Toplama** → Obje fizikten çıkar, bara uçar (trail efektiyle).
4. **Eşleşme kontrolü** → Barda aynı türden 3 obje yan yana gelirse pop olur.
5. **Şok dalgası** → Pop, fiziksel impulse yayar; yığın sarsılır, alttaki objeler yüzeye çıkar.
6. **Tekrar** → Yığın boşalana kadar devam eder.

---

## 3. Win ve Fail Koşulları

### Win (Kazanma)
- Yığındaki **tüm** objeler toplandı **VE** bar tamamen boş.
- Seviye sonu skor hesaplanır, streak artar.

### Fail (Kaybetme)
- Toplama barı 7/7 dolar ve **eşleşme yapılamaz**.
- Fail nedeni: `board_full`
- Win streak sıfırlanır.

---

## 4. Kontrol Şeması

| Girdi | Davranış |
|-------|----------|
| **Tap (tek parmak)** | Raycast ile obje seçimi, bara ekleme |
| Scroll/drag/swipe | ❌ Yok — sıfır karmaşıklık |
| Uzun basma | ❌ Yok |

**Hedef platform:** Portre mod, tek elde oynanabilir.  
**Sıfır metin kuralı:** Oyun arayüzünde okunması gereken metin minimum; mekanik kendini gösterir.

---

## 5. Mekanik Kuralları

### 5.1 Toplama Barı (TileBar)

| Parametre | Değer | Kaynak |
|-----------|-------|--------|
| Slot sayısı (varsayılan) | 7 | `GameConfig.maxBarSlots` |
| Near-miss eşiği | 6 slot dolu | `GameConfig.nearMissThreshold` |
| Genişletilebilir slot (booster) | 8 | Rewarded reklam sonrası |

**Yerleştirme kuralı:** Yeni obje, barda aynı tipteki objelerin yanına sıralı eklenir (`GetInsertIndex`). Bu, 3'lü eşleşmeyi kolaylaştırır.

**Eşleşme kontrolü:** Barda ardışık 3 aynı tip obje varsa **pop** tetiklenir.

### 5.2 Şok Dalgası (Diferansiyasyon Twist'i)

Her pop sonrası fiziksel bir patlama kuvveti yayılır:

| Parametre | Değer | Kaynak |
|-----------|-------|--------|
| Kuvvet | 15 N (impulse) | `GameConfig.shockwaveForce` |
| Yarıçap | 5 birim | `GameConfig.shockwaveRadius` |
| Yukarı kaldırma çarpanı | 0.5 | `GameConfig.shockwaveUpwardsModifier` |

**Etki:** Civar objeler savrulur, yığın yeniden düzenlenir → altta gizli objeler açığa çıkar → **sürpriz = değişken ödül hissi**.

### 5.3 Kombo Sistemi

Ardışık eşleşmeler 2 sn'lik pencere içinde yapılırsa kombo zinciri başlar:

| Parametre | Değer | Kaynak |
|-----------|-------|--------|
| Kombo penceresi | 2.0 sn | `GameConfig.comboWindow` |
| Pitch artışı | +0.08/kombo | `GameConfig.comboPitchStep` |
| Maks pitch | 1.5 | `GameConfig.comboMaxPitch` |

Kombo zinciri kırılınca pitch 1.0'a döner.

### 5.4 Puan Sistemi

| Eylem | Puan | Kaynak |
|-------|------|--------|
| 3'lü eşleşme (pop) | +100 | `GameConfig.matchScore` |
| Coin dönüşümü | skor / 10 | `UIManager.OnLevelCompleted` |

### 5.5 Booster'lar

| Booster | Tetikleyici | Etki | Reklam |
|---------|------------|------|--------|
| **Shuffle (Karıştır)** | HUD butonu | Tüm objeleri havaya savurur, rastgele düşürür | Rewarded (`shuffle_booster`) |
| **+1 Slot** | HUD butonu veya Fail ekranı | Bar kapasitesi geçici olarak 8'e çıkar | Rewarded (`add_slot_booster` / `continue_fail_booster`) |

---

## 6. Zorluk Eğrisi

Zorluk, `DifficultyService` tarafından seviye numarasına göre eğriyle hesaplanır:

| Parametre | Başlangıç | Bitiş (Lv.100) | Kontrol |
|-----------|-----------|-----------------|---------|
| Toplam obje (N) | 18 | 63 | `GameConfig.totalObjectsCurve` |
| Tür sayısı (T) | 3 | 10 | `GameConfig.typeCountCurve` |

**Tür sayısı alt sınırı (T ≥ 4) — tasarım kuralı:** Toplama barı 7 slot olduğu ve
aynı tipteki objeler bara bitişik sıralandığı için, bar yalnızca 2 haneye kadar
her tipten taşıyabilir (3.'sü gelince anında pop olur). T=3 veya altıyla bar
matematiksel olarak asla 7'ye ulaşamaz — near-miss ve fail **gerçekleşemez**.
Bu yüzden T her seviyede en az **4** olmalı (`DifficultyService` bunu zorunlu
kılar). Bu olmadan near-miss UI'ı (bar titremesi) sahte bir uyarı olur.

### Nefes Seviyeleri (Breath Levels)

Her **5 seviyede bir** (yapılandırılabilir: `breathLevelInterval`) zorluk düşürülür:
- N × 0.6 çarpanı (`breathLevelMultiplier`) — tam etkili, seviye kısalır.
- T − 1 azaltma (`breathLevelTypeReduction`) — **§6'daki T≥4 tabanı yüzünden erken
  seviyelerde (T eğrisi henüz 4-5 civarındayken) çoğu zaman görünür etkisi olmaz**
  (2026-07-13 düzeltmesi: taban indirimden SONRA uygulanıyor, güvenlik amaçlı).
  Curve T yükseldikçe (T>5 civarı) tür azaltma tekrar hissedilir olur. Nefes
  seviyesinin asıl kolaylaştırıcı etkisi bu aralıkta yalnız obje sayısı azalmasıdır.

**Amaç:** Near-miss ve akış (flow) dengesini korumak. Oyuncu sürekli zorlanmaz, "başardım" hissinin ritmik olarak tekrarlanması sağlanır.

### Sayı Kuralları
- N her zaman **3'ün katı** olarak yuvarlanır.
- Her tür en az **3 obje** içerir (eşleşme garantisi).

---

## 7. Seviye Üretimi

Tamamen **algoritmik** — elle seviye tasarımı sıfır.

1. `seed(level_id)` ile deterministik rastgelelik
2. T tür seç → her türden 3k obje dağıt
3. Fizik kutusuna rastgele pozisyon + rotasyonla düşür
4. **SolvabilityBot** greedy çözücüyle doğrula
5. Çözemezse seed +1000 ile tekrar dene (max 100 deneme)
6. Çözülebilir layout bulunursa `LevelData` oluştur

> Detaylı algoritma: [06-LEVELGEN.md](06-LEVELGEN.md)

---

## 8. Oturum Ritmi

| Metrik | Hedef |
|--------|-------|
| Seviye süresi (erken seviyeler, N≈18-21) | **~30-70 sn** (2026-07-13 düzeltmesi — eski "2-4 dk" hedefi gerçek obje sayısıyla tutarsızdı) |
| Seviye süresi (üst seviyeler, N→63) | 2–4 dk'ya doğru uzar |
| Oturum süresi (günlük) | 15–20 dk |
| Oturum uzunluğu | 2–5 dk (kuyruk/metro/mola) |

**Not:** Kısa açılış seviyeleri hyper-casual onboarding için doğru tercih (hızlı ilk
kazanım); "2-4 dk" hedefi yalnız üst seviyelerde gerçekleşir, dokümanın eski hâli
level 1'i de aynı hedefe bağlıyordu — bu artık düzeltildi, kod değişmedi.
**Süre baskısı yok** (zen modu). Timer v2 işi.

---

## 9. Monetizasyon Yerleşimleri (v1 — Tümü Dummy)

| Tür | Placement | Koşul |
|-----|-----------|-------|
| **Interstitial** | Seviye sonu (Win → Next) | Frequency cap: min 30 sn aralık |
| **Coin** (2026-07-13 eklendi) | Shuffle booster | Yeterli coin varsa (`GameConfig.shuffleCoinCost`, varsayılan 20) doğrudan harcanır |
| **Rewarded** | Shuffle booster | Coin yetmezse fallback |
| **Rewarded** | +1 Slot booster | Oyuncu tıklarsa |
| **Rewarded** | Fail → Devam et | Oyuncu tıklarsa |
| **Rewarded** | Win → 2x ödül | Oyuncu tıklarsa |
| **IAP** | remove_ads (non-consumable) | v2 işi |

> `remove_ads` satın alınmışsa interstitial'lar kapanır, rewarded açık kalır.
> Coin artık `CurrencyService` ile kalıcı (önceden yalnız Win ekranında gösterilip
> hiç saklanmıyordu — kazanılan coin'in hiçbir işlevi yoktu). Detay: 07-SCORING_AND_ECONOMY.md

---

## 10. Psikoloji Checklist

Bu oyundaki her tasarım kararı aşağıdaki psikolojik kaldıraçlara karşı denetlenir:

| İlke | Uygulanış | Ölçüm |
|------|-----------|-------|
| **Değişken ödül** | Şok dalgası → gizli objeler ortaya çıkar (sürpriz) | Oturum/gün, retry |
| **3 saniye kuralı** | Mekanik hem oyunda hem reklamda 3 sn'de anlaşılır | CPI, CTR |
| **Sıfır bilişsel yük** | Tek parmak, portre, sıfır metin | Tutorial tamamlama |
| **Juice üründür** | Her etkileşimde partikül + ses + haptik | Playtime |
| **Near-miss** | Bar 6/7'de titreme + gerilim sesi | Retry oranı |
| **Zeigarnik etkisi** | Streak alevi, seviye sayacı | D1 dönüş |
| **Oturum ritmi** | 2–4 dk bölümler | Ort. oturum süresi |

---

## 11. Kapsam Dışı (v2 İşi)

- ❌ Timer/süre baskısı
- ❌ Meta katman (harita, koleksiyon albümü)
- ❌ Multiplayer
- ❌ Gerçek IAP/Reklam SDK entegrasyonu
- ❌ Sunucu tarafı
- ❌ Store yayını öncesi ASO

---

## 12. Değişiklik Geçmişi
*Yalnız kodu zaten yazılmış bir bölüm değişince satır ekle. Kod Etkisi "Var" ise
`14-BACKLOG.md` → Tasarım Senkron Görevleri'ne T-5xx aç, rozeti 🔴/🟡 yap. Rozeti
yalnız kodu güncelleyen taraf 🟢'ye çeker (`GameFactory` ADR-0006).*

| Tarih | Değişen bölüm | Özet | Kod Etkisi | Backlog | Durum |
|---|---|---|---|---|---|
| 2026-07-13 | §6 (yeni tür sayısı alt sınırı kuralı) | T≥4 zorunluluğu eklendi: T≤3 iken near-miss/fail matematiksel olarak imkânsızdı (bar 7 slot, aynı tip bitişik sıralama) | Var — `DifficultyService.cs` | — | 🟢 Uygulandı |
| 2026-07-13 | §9/10 (görsel kimlik) | Placeholder gri/mavi/turuncu palet yerine sıcak tema altyapısı (UITheme) planı | Var — Unity'de wiring gerekiyor | T-503 | 🟡 Kod hazır, wiring bekliyor |
| 2026-07-13 | §6 (nefes seviyesi açıklaması) | A3 ajan incelemesi: T-1 azaltma erken seviyelerde T≥4 tabanı yüzünden görünür etki yaratmıyor; metin doğru davranışı yansıtacak şekilde düzeltildi | Yok — yalnız doküman doğruluğu | — | 🟢 Uygulandı |
| 2026-07-13 | §8 (oturum ritmi) | A3 ajan incelemesi: "2-4 dk/seviye" hedefi level 1'in gerçek obje sayısıyla (18) tutarsızdı; erken/geç seviye ayrımıyla düzeltildi | Yok — yalnız doküman doğruluğu | — | 🟢 Uygulandı |
| 2026-07-13 | §9 (monetizasyon) | Coin artık `CurrencyService` ile kalıcı; Shuffle booster coin ile de açılabiliyor (A3: "coin işlevsizdi") | Var — `CurrencyService.cs`, `UIManager.cs`, `GameConfig.cs` | — | 🟢 Uygulandı |

---

*Bu doküman, oyunun teknik implementasyonu için tek kaynak olarak kullanılır. Çelişki durumunda bu dosya esastır.*
