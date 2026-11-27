# Toy Pile Web Prototype — Oynanış ve Zorluk Planı

**Son güncelleme:** 2026-11-27
**Durum:** 3D Katmanlı Örtüşme (Layer Occlusion), Fiziksel Şok Dalgası Sıçraması ve Gelişmiş Seviye Eğrisi uygulandı.

## 1. Uygulanan Çözümler ve Davranış Sözleşmesi

### A. 3D Katmanlı Örtüşme ve Kilit Mekanizması
- **Gerçek 3D Yığın:** 2 ila 4 katmanlı kademeli piramit yığınları (`createSlots`).
- **Örtüşme ve Kilit Algoritması:** Üst katmandaki herhangi bir aktif taşın altında kalan taşlar otomatik olarak kilitlenir (`isBlocked: true`) ve %38 parlaklığa karartılır.
- **Kilitli Dokunuş Geri Bildirimi:** Kilitli taşa dokunulduğunda kilit sesi çalar, taş titrer ve bara eklenmez.
- **Canlanma / Uyanma (Wake-Up):** Üstteki taş kaldırıldığında altındaki taş anında parlak rengine döner, 1.16x yaylanma zıplaması yapar ve hafif bir çan sesi verir.

### B. Şok Dalgası Kaskadı
- 3'lü patladığında (POP) sahnede kalan tüm taşlar mikro fiziksel darbe alır (+0.12 Y sıçrama ve hafif açısal rotasyon); yığın sallanarak yerine oturur.

### C. Zorluk Eğrisi Modeli
- **Level 1:** 18 Taş / 4 Tür / 2 Katman (Öğretici & yumuşak örtüşme).
- **Level 2:** 24 Taş / 4 Tür / 3 Katman (3 katmanlı piramit).
- **Level 3:** 24 Taş / 5 Tür / 3 Katman (5 türün getirdiği bar baskısı).
- **Level 4:** 30 Taş / 5 Tür / 4 Katman (Derin kilitler ve Near-miss gerilimi).
- **Level 5:** 18 Taş / 4 Tür / 2 Katman (Nefes seviyesi).
- **Level 6–8:** 30–36 Taş / 5–6 Tür / 4 Katman (Usta bulmaca yığını).
- **Level 9:** 24 Taş / 4 Tür (Nefes seviyesi).
- **Level 10+:** 36+ Taş / 6 Tür (İleri seviye).

## 2. İnsan Doğrulama Kapısı

1. Üst kattaki canlı taşlar ile alttaki gölgeli taşların görsel kontrastı.
2. Alttaki taşa basıldığında kilitlenip bara girmemesi.
3. Üstteki taş alınınca alttakinin canlanıp zıplaması.
4. Her POP anında kalan yığının zıplayarak sarsılması.
5. Seviye 2 ve 3'e geçildiğinde artan katman ve tür sayısıyla oyunun stratejik derinliği.
