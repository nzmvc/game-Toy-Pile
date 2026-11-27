# Toy Pile — Web Prototype

**Son güncelleme:** 2026-11-27 · **M5-Web proof of concept (v1.4 — 3D Layer Occlusion, Physical Pile & Progressive Difficulty)**

Babylon.js + React + TypeScript ile geliştirilmiş tam oynanabilir dikey dilimdir. Unity reposundaki mevcut değişiklikleri bozmadan `web-prototype/` altında yaşar.

## Çalıştırma

```bash
npm install
npm run dev
```

Build doğrulaması:

```bash
npm run build
```

## Yapılan İyileştirmeler & Kapsam

### 1. 3D Katmanlı Yığın, Geometri Standardı ve Renk Görünürlüğü
- **Geometri ve Katman Standardizasyonu (Clipping/Kesişme Çözüldü):**
  - Tüm 6 obje geometrisi (kutu, silindir, ezik küre, yassı simit, yatay kapsül, cevher) ~0.34 - 0.38 birim yükseklikte standartlaştırıldı ve köşeleri `bakeCurrentTransformIntoVertices()` ile donduruldu.
  - Simit (torus) tekerlek gibi dikey dikilmek yerine yatay (flat) olarak konumlandırıldı; böylece katmanları dikey dilimleme ve diğer objelerin içine geçme sorunu tamamen giderildi.
  - Katman adımı `0.44`, zemin `0.22` ve ızgara aralığı `1.30` olarak ayarlandı; her katmandaki taş bir alttakinin üstünde temiz bir temasla oturur, birbirine batmaz.
- **Engelli / Kilitli Taşlar (Renk Kimliği Korundu):**
  - Üstünde başka bir taş bulunan alt katmandaki taşlar artık çamur kahverengisine dönmez! Orijinal renkleri (%85 parlaklık) ve hafif yarı saydamlık (%72 mesh visibility) ile korunur; oyuncu alttaki taşın mercan, turkuaz veya sarı olduğunu net şekilde görürken, üst katmanın altında kilitli olduğunu rahatça anlar.
  - Kilitli bir taşa dokunulduğunda kilit sesi çalar (`sfx.playBlocked`), taş hafifçe titrer (wobble) ve *"Locked! Remove the top toys first."* uyarısı çıkar; bara eklenmez.
- **Canlanma / Uyanma Efekti (Wake-Up Animation):**
  - Üstteki taş toplanıp veya patlayıp kalktığında, altındaki taşlar anında %100 opaklığa döner, küçük bir yaylanma zıplaması yapar (scale 1.16x) ve kilit açılma sesi (`sfx.playWakeUp`) verir!

### 2. Şok Dalgası Fiziksel Kaskadı (Physical Shockwave Impulse)
- Her 3'lü eşleştiğinde (POP) sadece kamera sarsılmaz; yığındaki tüm diğer aktif 3D taşlar **fiziksel bir mikro sıçrama (hop/jolt: +0.12 Y)** ve hafif dönüş sarsıntısı yaparak yerine oturur. Yığının canlılığı ve sürpriz hissi sağlanır.

### 3. Giderek Zorlaşan Seviye Eğrisi (Deterministik)
- **Level 1 (Öğretici & 2 Katman):** 18 Taş, 4 Tür. Üst katta 6 serbest taş, altta 12 taş. 3 öğretici hedefi en üst katmandadır.
- **Level 2 (3 Katmanlı Piramit):** 24 Taş, 4 Tür, 3 katman. İlk derin örtüşme ve kilit açma pratikleri.
- **Level 3 (5 Tür & İlk Tuzaklar):** 24 Taş, 5 Tür, 3 katman. 5 tür girdiği için bar (7 slot) hızla dolma riskiyle karşılaşır.
- **Level 4 (4 Katmanlı Derin İstif):** 30 Taş, 5 Tür, 4 katman. Gerçek Near-miss ve stratejik seçim baskısı.
- **Level 5 (Nefes Seviyesi):** 18 Taş, 4 Tür, 2 katman. Gerilim sıfırlanır, kombo patlamaları.
- **Level 6–8 (Usta Meydan Okuması):** 30–36 Taş, 5–6 Tür, 4 katman. Çoklu örtüşme ve daralan bar kararları.
- **Level 9 (Nefes Seviyesi):** 24 Taş, 4 Tür.
- **Level 10+ (Usta Yığını):** 36+ Taş, 6 Tür, 4 katman.

### 4. Bar Düzeni ve FTUE
- **Ardışık Gruplama (`groupBarTiles`):** Taşlar barda daima aynı renkler yan yana olacak şekilde dizilir.
- **Eşleşme Parlaması:** 3'lü tamamlandığında slotlar 260 ms parlar (`matching-pulse`), ardından patlar.
- **Öğretici Koruması:** Öğretici modalı kesin olarak sadece Level 1'e aittir; sonraki seviyelerde asla çıkmaz.
- **Test Araçları:** Sayfa altındaki `⚡ TEST FAIL (7/7)` ile fail modalı ve `+1 Slot` kolayca test edilebilir.

## İnsan QA Senaryoları

1. **Katmanlı Yığın ve Karartma:** Seviye 1'de üst kattaki açık renkli taşların yanında, altta kalan taşların **gölgeli/karanlık** durduğunu görün.
2. **Kilit Testi:** Alttaki gölgeli bir taşa dokunun; taşın titreyip kilit sesi verdiğini ve *"Locked! Remove the top toys first"* uyarısının çıktığını, bara girmediğini doğrulayın.
3. **Kilit Açılma (Uyanma):** Üstteki açık taşa dokunup toplayın; altındaki taşın anında parlayarak zıpladığını ve artık tıklanabilir hale geldiğini görün.
4. **Şok Dalgası Sıçraması:** Bir 3'lü POP yaptığında sahnede kalan diğer taşların hafifçe yukarı zıplayıp (hop) sarsıldığını gözlemleyin.
5. **Level 2 & 3 Zorluk Farkı:** Level 1'i tamamlayıp `NEXT LEVEL`'a geçin; 3 katmanlı piramidin oluştuğunu, tür ve katman sayısının artarak oyunun gerçek bir bulmacaya dönüştüğünü deneyimleyin.
