# Makine 6 — Pazarlanabilirlik (CPI) Test Planı

**Makine:** M6 · **Girdi:** Oynanabilir prototip veya gameplay videosu  
**Çıktı:** CPI, CTR, IPM verileri → M7'ye (Veri & İnfaz) teslim

---

## 1. Amaç

Oyunun kod yazımı tamamlanmadan veya tamamlandıktan hemen sonra, **gerçek kullanıcılarla reklam testi** yaparak pazarlanabilirliği ölçmek. Bu, fabrikanın en kritik filtresinden biridir — CPI eşiğini geçemeyen oyun **öldürülür**.

> **Altın kural:** Oyunu değil, önce reklamı test et. Sahte gameplay videosuyla bile CPI ölçülebilir; fikri kod yazmadan öldürmek fabrikanın en kârlı işlemidir.

---

## 2. Test Bütçesi ve Dağılımı

| Parametre | Değer | Not |
|---|---|---|
| Toplam bütçe | **$100 – $200** | İlk CPI testi için yeterli |
| Platform | TikTok Ads + Meta (Facebook/Instagram) | İkisi birden test edilmeli |
| Dağılım | %50 TikTok + %50 Meta | Eşit dağılım, sonra kazananı ölçekle |
| Süre | **3-5 gün** | Yeterli veri toplamak için |
| Hedef ülke | **US** (birincil), TR (ikincil) | US CPI sektör standardı referansı |
| Format | Dikey video (9:16) | Mobil öncelikli |

---

## 3. Kreatif Video Hazırlığı

### 3 Saniye Kuralı

Reklamın ilk 3 saniyesi mekaniği **göstermeli** — metin yerine aksiyon:

```
İlk 1 sn: Problem göster (yığılmış, dağınık objeler)
2-3 sn:   Çözüm göster (tap → obje uçar → eşleşme → patlama)
4-15 sn:  Satisfying loop (şok dalgası, kaskad, kombo zinciri)
Son kare:  CTA (Call to Action) veya logo
```

### Kreatif Matris (3-5 Video)

| # | Kanca (Hook) | Süre | Format | Odak |
|---|---|---|---|---|
| 1 | "Bu kadar zor olmamalı..." (near-miss) | 15 sn | Gameplay kaydı | Gerilim → çözüm |
| 2 | Doğrudan aksiyona gir (şok dalgası) | 10 sn | Gameplay kaydı | Satisfying patlama |
| 3 | "Bu sesi duy!" (ASMR vurgusu) | 15 sn | Gameplay + ses vurgusu | Juice/ses |
| 4 | Zorluk karşılaştırması (kolay → zor) | 20 sn | Split-screen | İlerleme hissi |
| 5 | Fail → reklam izle → başarı | 15 sn | Hikaye formatı | Merak/çözüm |

### Video Kayıt Araçları

| Araç | Kullanım |
|---|---|
| **Cihaz ekran kaydı** | `adb shell screenrecord` (Android) veya iOS kayıt |
| **Unity Recorder** | Editor'den yüksek kaliteli kayıt |
| **CapCut** | Düzenleme, metin ekleme, müzik |
| **Veo / Runway** | AI ile gameplay benzeri video üretimi (opsiyonel) |

---

## 4. Platform Ayarları

### TikTok Ads

1. TikTok Ads Manager'da hesap aç
2. Kampanya tipi: **App Install** (veya Traffic — landing page'e)
3. Hedefleme: US, 18-45, Gaming ilgi alanı
4. Günlük bütçe: **$20-30**
5. Bid stratejisi: **Lowest Cost** (otomatik)

### Meta Ads (Facebook/Instagram)

1. Meta Business Suite'te reklam hesabı
2. Kampanya tipi: **App Installs**
3. Yerleşim: Instagram Reels + Facebook Feed + Stories
4. Hedefleme: US, 18-45, Casual Games ilgi alanı
5. Günlük bütçe: **$20-30**
6. Kreatif: Her video ayrı ad set

---

## 5. Hedef Metrikler (M7 Karar Eşikleri)

| Metrik | 🟢 Mükemmel | 🟡 Kabul | 🔴 Öldür |
|---|---|---|---|
| **CPI** (Cost Per Install) | < $0.30 | $0.30 – $0.40 | > $0.40 |
| **CTR** (Click-Through Rate) | > %2.0 | %1.5 – %2.0 | < %1.5 |
| **IPM** (Installs Per Mille) | > 5.0 | 2.0 – 5.0 | < 2.0 |

### Video Performans Metrikleri

| Metrik | İyi | Not |
|---|---|---|
| Video Completion Rate | > %15 (15 sn video) | İlk 3 sn'de kaybediyorsan hook zayıf |
| Hook Rate (ilk 3 sn izleme) | > %40 | Mekaniğin anlaşılırlığını ölçer |
| Thumb Stop Rate | > %20 | Scroll'u durdurabiliyor mu |

---

## 6. Karar Akışı → M7'ye Geçiş

```mermaid
flowchart TD
    A["3-5 Kreatif Video Hazırla"] --> B["TikTok + Meta'da Yayınla"]
    B --> C{"3-5 gün veri topla"}
    C --> D["CPI, CTR, IPM verilerini çek"]
    D --> E{"Tüm metrikler 🟢?"}
    E -- Evet --> F["✅ BÜYÜT — Soft launch'a geç"]
    E -- Hayır --> G{"Tek zayıf metrik?"}
    G -- Evet --> H["🟡 DÜZELT — 1 iterasyon hakkı"]
    H --> I["Kreatifi veya mekaniği revize et"]
    I --> B
    G -- Hayır --> J["🔴 ÖLDÜR — Sonraki prototipe geç"]
```

### Karar Raporu Formatı (M7 Girdisi)

```markdown
## CPI Test Raporu — Toy Pile
**Tarih:** ____
**Bütçe:** $____
**Süre:** ____ gün

### Metrikler
| Platform | CPI | CTR | IPM | Durum |
|----------|-----|-----|-----|-------|
| TikTok   |     |     |     |       |
| Meta     |     |     |     |       |

### En İyi Kreatif
- Video #__: CPI $____, CTR %____

### Karar
**[ ] BÜYÜT  [ ] DÜZELT  [ ] ÖLDÜR**

### Gerekçe
(3-5 madde)
```

---

## 7. Toy Pile İçin Özel Notlar

### Reklamda Vurgulanacak Öğeler

1. **Şok dalgası** — ana diferansiyasyon: "her eşleşme patlatır, yığın sarsılır"
2. **Satisfying ses** — tap, pop, kombo pitch artışı
3. **Near-miss gerilimi** — bar 6/7 dolduğunda titreme
4. **Renkli oyuncak objeleri** — görsel çekicilik

### Reklam Yapmadan Önce Gerekli

- [ ] Gerçek 3D asset'ler yüklü (primitif şekillerle kreatif çekilmez)
- [ ] Ses efektleri atanmış (ASMR hook'u için şart)
- [ ] En az 5 seviye pürüzsüz oynanıyor (video kaydı için)
- [ ] 60 FPS cihazda doğrulanmış

---

## 8. Ek: TikTok Reklam Senaryosu ve Kancaları (T-301 & T-302)

### 🎯 3 Alternatif Başlangıç Kancası (T-302)

#### Kanca 1: "Zeka Testi / Meydan Okuma" (IQ / Challenge Hook)
* **Görsel:** Oyuncu ekranı dikey modda hızlıca doldurur. Bar `6/7` doludur, tam kaybedecekken şok dalgasıyla son 3'lüyü bulup kazanır.
* **Metin Overlay:** "Sadece 130 IQ üzeri olanlar bu yığını kilitlemeden temizleyebilir! 🧠💥"
* **Ses/Müzik:** Hızlı tempo, gerilimli tınılar, sonda büyük bir çan sesi (Win sfx).

#### Kanca 2: "ASMR / Satisfying" (Rahatlatıcı / Düzenleme Kancası)
* **Görsel:** Oyuncak yığını dökülürken çıkan fizik sesleri ve ardından ritmik olarak klik-klik-klik sesleriyle ardı ardına yapılan hızlı kombo eşleşmeler.
* **Metin Overlay:** "Beynini rahatlatmak istiyorsan buraya gel... 🤤✨ #Satisfying"
* **Ses/Müzik:** Müziksiz, sadece oyunun kendi yüksek kaliteli kombo sfx'leri (pitch artışlı) ve şok dalgası patlama sesleri.

#### Kanca 3: "Dağınıklık vs Düzen" (Messy Room/Organization Hook)
* **Görsel:** Split-screen (ikiye bölünmüş ekran). Üstte dağınık oda videosu, altta Toy Pile oynanışı ve yığının temizlenmesi.
* **Metin Overlay:** "Odanı temizlemek istemediğinde yaptığın o aktivite... 🧸🧹"
* **Ses/Müzik:** Trend bir TikTok arka plan müziği.

---

### 🎬 15 Saniyeli Reklam Oynanış Senaryosu (T-301)

| Süre | Görsel Akış (Video) | Metin Overlay (Yazı) | Ses / Müzik (SFX) |
| :--- | :--- | :--- | :--- |
| **00:00 - 00:03** | **[Kanca]** Yukarıdan oyuncaklar slow-motion dökülür. Yere çarpınca esner/büzüşür. | "BU YIĞINI BİTİREBİLİR MİSİN? 🧐" | Tok düşme sesleri + Yükselen gerilim müziği |
| **00:03 - 00:07** | **[Eşleştirme]** Ardı ardına 3 top toplanır. Ses tonu gitgide incelir (pitch artışı). | "KLİK! KLİK! KLİK! 💥" | Giderek incelen klikler ➔ Match Pop! |
| **00:07 - 00:11** | **[Şok Dalgası]** Büyük patlamayla şok dalgası tüm yığını havaya savurur. | "ŞOK DALGASI! 🌊✨" | Tok patlama sesi + Kamera sarsıntı hışırtısı |
| **00:11 - 00:13** | **[Near-Miss]** Oyuncu barı `6/7` doldurur, son anda eşleme yapıp kurtulur. | "EYVAH! KİLİTLENİYOR! 😱" | Kalp atışı sesi + Alarm tınısı (Near-Miss) |
| **00:13 - 00:15** | **[Kazanma]** Ekran konfetiyle dolar ve CTA (Play Now) butonu belirir. | "KAZANDIN! 🎉 Play Now!" | Coşkulu zafer müziği (Win fanfare) |

---

*Bu doküman Makine 6'nın çıktı planıdır. Test sonuçları [13-QA.md](13-QA.md) ve karar raporu DEVFLOW'a eklenir.*
