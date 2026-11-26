# Toy Pile — Web Prototype

**Son güncelleme:** 2026-11-27 · **M5-Web proof of concept**

Babylon.js + React + TypeScript ile hazırlanmış tek seviyelik web-playable dikey dilimdir. Unity reposundaki mevcut değişikliklere dokunmadan `web-prototype/` altında yaşar.

## Çalıştırma

```bash
npm install
npm run dev
```

Build doğrulaması:

```bash
npm run build
```

## Kapsam

- 18 oyuncak / 6 tür / tap picking
- Açılış FTUE'si yalnız ilk level'da gösterilir; ilk üç eşleşme parlayan oyuncaklarla adım adım öğretilir
- 3'lü eşleşme, 7-slot bar, near-miss ve win modalı
- Hatalı üçlüden sonra seçimler korunur; bar'ın tamamında yeni oluşan eşleşmeler aranır
- Shockwave overlay, combo, coin ve streak HUD
- `shuffle`, `+1 slot`, `2x reward` davranışları gerçek SDK olmadan rewarded stub
- Babylon pointer akışı yalnız gerçek `POINTERPICK` olaylarını işler; React state callback kapanı yoktur

## İnsan QA

1. Mobil viewportta oyunu aç; öğretici modalda hedefin “aynı renkten 3 oyuncak” olduğunu doğrula.
2. `START LEVEL` sonrası parlayan ilk oyuncağa dokun; mesajın sıradaki parlayan oyuncağı gösterdiğini doğrula.
3. İlk üç eş oyuncak tamamlanınca POP mesajı, shockwave ve toy bar temizlenmesini doğrula.
4. Öğretici bittikten sonra farklı renklerden üç taşı seç; üç seçimin de outline ve toy bar slotu ile göründüğünü doğrula.
5. Dördüncü ve beşinci seçimlerle aynı renkten üçüncü taşı tamamla; önceki hatalı seçimler bar'da kalırken eşleşen üçlünün POP ile silindiğini doğrula.
6. Yeni level'a geç; ilk öğretici popup'ının tekrar çıkmadığını doğrula.
7. Shuffle ve +1 Slot butonlarının para harcamadan stub olduğu açık olmalı.
8. Unity geçişi veya kampanya kararı verme; bu build yalnız M5-Web insan game-feel kontrolüdür.
