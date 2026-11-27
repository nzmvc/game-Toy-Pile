# Antigravity Prompt — Toy Pile geliştirme devamı

Aşağıdaki görevi `game-toy-pile` reposunda otonom olarak uygula. Ara yönlendirme bekleme; ancak kapsamı büyüten, Unity portuna geçen, para harcayan, store/kampanya işlemi yapan veya geri dönüşü zor bir karar gerektiren noktada dur ve insana sor.

## Rol ve bağlam

Sen Toy Pile oyununun geliştirme ajanısın. Oyun fikri:

- Tap triple-match.
- Portre mod.
- Oyuncu fizik kutusundaki objelere dokunur.
- Aynı tip/renkten 3 obje toplanınca POP olur.
- POP, satisfying shockwave/cascade hissi verir.
- Oyuncu kutuyu tamamen boşaltınca level kazanır.
- Oyun hyper/hybrid-casual; kontrol yalnızca tap olmalı.
- Timer, hikâye, multiplayer, karmaşık meta ve elle hazırlanmış çok sayıda level bu aşamada yok.

Bu repo Unity oyununun ana reposudur. Ayrı web prototipi şu klasördedir:

```text
/Users/nazimavci/dev/GitHub/game-toy-pile/web-prototype
```

GameFactory referans dokümanları şu repodadır:

```text
/Users/nazimavci/dev/GitHub/GameFactory/games/toy-pile/
/Users/nazimavci/dev/GitHub/GameFactory/ops/esikler.md
```

## Önce oku

İlk olarak aşağıdaki dosyaları oku ve mevcut kodla karşılaştır:

1. `CLAUDE.md`
2. `AGENTS.md`
3. `docs/04-GDD.md`
4. `docs/05-GAME_MECHANICS.md`
5. `docs/08-SCREEN_FLOW.md`
6. `docs/09-SCREEN_DESIGN.md`
7. `docs/10-JUICE_GUIDE.md`
8. `docs/14-BACKLOG.md`
9. `/Users/nazimavci/dev/GitHub/GameFactory/games/toy-pile/gdd-lite.md`
10. `/Users/nazimavci/dev/GitHub/GameFactory/games/toy-pile/hybrid-casual-economy-v1.md`
11. `/Users/nazimavci/dev/GitHub/GameFactory/CONTEXT.md`
12. `/Users/nazimavci/dev/GitHub/GameFactory/ACTIONS.md`
13. `web-prototype/src/main.tsx`
14. `web-prototype/src/styles.css`
15. `web-prototype/PLAN.md`

Önce `git status` al. Kullanıcının mevcut değişikliklerini silme, resetleme veya üzerine yazma. Unity reposundaki mevcut asset ve kod değişikliklerini koru.

## Mevcut kullanıcı geri bildirimi

Kullanıcı şu problemleri bildirdi:

1. Başlangıçta veya sağ altta bir obje beyaz/seçili gibi görünüyordu.
2. Seçilen objelerin görünür geri bildirimi zayıftı.
3. Slotlar dekoratif görünüyordu; oyuncu slotların ne işe yaradığını anlamıyordu.
4. Hatalı seçimden sonra oyun bazen kilitleniyordu.
5. Üçlü eşleşme çalışıyor; 3 aynı parça tıklanınca kaybolması doğru.
6. Yeni level'da ilk öğretici popup'ının tekrar çıkmaması isteniyor.
7. Oyun eğlenceli kalırken hafifçe zorlaşmalı.

## Öncelik 1 — Web prototipinde bug ve geri bildirim düzeltmesi

Çalışmayı önce `web-prototype` içinde yap. Bu aşamada Unity koduna aynı davranışlar doğrulanmadan geniş kapsamlı mekanik değişikliği yapma.

### A. Seçim görseli

- Başlangıçta `selected` ve `selectedRef` boş olmalı.
- Herhangi bir obje başlangıçta beyaz/seçili görünmemeli.
- Öğretici hedefi ile gerçek seçili obje görsel olarak farklı olmalı:
  - Öğretici hedefi: altın/sarı emissive + belirgin ama nazik outline.
  - Gerçek seçili obje: kendi rengi korunmalı, koyu outline ve hafif scale punch almalı.
- Seçim feedback'i yalnızca CSS/HUD ile değil, 3D mesh üzerinde de görülmeli.
- Babylon callback'lerinde stale React state kullanma. Gerekirse `useRef` ile güncel oyun state'ini tut.
- Pointer olaylarını yalnız gerçek `POINTERPICK` olaylarında işle.

### B. Öğretici

- İlk level başında amaç açıkça anlatılmalı: aynı renkten/tipten 3 obje seç ve kutuyu temizle.
- İlk üç eşleşmede oyuncu yönlendirilebilir.
- FTUE tamamlandıktan sonra `NEXT LEVEL`/reset ile öğretici popup'ı tekrar açılmamalı.
- Öğretici state'i level resetinden bağımsız olarak tamamlandı bilgisiyle korunmalı.

### C. Bar/slot mantığı

Barın amacı oyuncuya görünür ve mekanik olarak anlamlı olmalı:

- Normal kapasite: 7 slot.
- Oyuncu seçtiği ama henüz eşleştiremediği objeleri burada taşır.
- Her slot dolduğunda seçimin rengi görünür olmalı.
- Aynı tipten 3 obje barın herhangi bir yerinde oluştuğunda otomatik POP olmalı.
- POP sonrası eşleşmeyen seçimler korunmalı; bar sıfırlanmamalı.
- 7 slotta 7 slot görünmeli; CSS grid gereksiz 8. kolon hissi vermemeli.
- `+1 Slot` kullanılırsa kapasite bu level için 8'e çıkmalı ve UI bunu açıkça göstermeli.
- Slot plakaları kalabalık boş kareler gibi görünmemeli; doluluk ve kapasite yeterince okunaklı olmalı.
- Bar etiketi mümkünse `TOY BAR · 3/7` gibi net bir formatta gösterilmeli.

### D. Near-miss ve fail

GDD sözleşmesine uygun olarak web prototipine minimal ama gerçek geri bildirim ekle:

- 6/7: bar kısa süre titremeli, renk/mesaj ile gerilim görünmeli; spam yaratma, cooldown kullan.
- 7/7 ve eşleşme yoksa fail durumu oluşmalı.
- Fail modalında:
  - `RETRY`
  - `+1 SLOT` veya `CONTINUE WITH +1 SLOT` stub aksiyonu
  bulunmalı.
- `+1 Slot` yalnızca level başına bir kez kullanılmalı.
- `RETRY` aynı level state'ini temiz şekilde yeniden başlatmalı.
- Fail sonrası oyun state'i kilitlenmemeli.

## Öncelik 2 — Eğlence ve game-feel

Kapsamı küçük tut. Aşağıdakileri mevcut Babylon/React yapısında uygula:

1. Tap feedback:
   - Mesh kısa süre squash/punch veya scale pulse.
   - Tap mesajı veya küçük görsel tepki.
2. Bar feedback:
   - Seçilen obje renkli slotta görünür.
   - Obje seçilirken kısa uçuş/lerp hissi mümkünse eklenir; ağır animasyon sistemi kurma.
3. Match feedback:
   - Üçlü aynı anda küçülerek veya pulse ederek kaybolsun.
   - `POP!` mesajı.
   - Shockwave overlay.
   - Hafif kamera shake veya sahne pulse; görüşü bozma.
4. Combo:
   - Arka arkaya hızlı eşleşmelerde combo artmalı.
   - Combo yalnızca sayısal HUD olmamalı; pop scale/mesaj/renk de hafifçe güçlenmeli.
5. Near-miss:
   - 6/7'de bar shake ve kısa uyarı.
   - Her tapte tekrar shake yapma; 500–800 ms cooldown kullan.
6. Win:
   - Sade konfeti/pulse.
   - Mevcut coin/streak stub davranışını bozma.

Ses veya harici asset eklemek zorunda değilsin. Mevcut assetleri kullan; yeni asset aramaya veya store asset üretmeye başlama.

## Öncelik 3 — Hafif zorluk artışı

Zorluğu timer ile artırma. Oyunun zen/satisfying kimliğini koru.

Web prototipinde minimum uygulanabilir level modeli oluştur:

| Level | Obje | Tür | Tasarım amacı |
|---|---:|---:|---|
| 1 | 18 | 4 | Öğretici ve kolay okunur ilk eşleşme |
| 2–3 | 18–24 | 4 | Daha fazla örtüşme, güvenli tekrar |
| 4 | 24 | 5 | İlk kontrollü tuzak çiftleri |
| 5 | 18 | 4 | Nefes seviyesi |
| 6–8 | 30–36 | 5–6 | Daha derin seçim ve near-miss |
| 9 | 24 | 4–5 | Nefes + yüksek combo fırsatı |
| 10+ | 36+ | 6 | Kontrollü tekrar baskısı |

Kurallar:

- Her level başlangıcında en az bir görünür/çözülebilir üçlü garanti et.
- Üretilemeyen veya çözülemeyen level'i reddet ve yeniden üret.
- Her 4–5 level'da nefes seviyesi kullan.
- Aynı anda yalnız bir zorluk değişkenini artır.
- Timer, can sistemi, hikâye veya harita ekleme.
- Level üretimi deterministik olsun: `seed(levelId)` veya eşdeğeri.

## Uygulama sınırı

Bu turda aşağıdakileri yapma:

- Gerçek reklam SDK'sı bağlama.
- Gerçek ödeme/IAP ekleme.
- Store işlemi yapma.
- Kampanya başlatma.
- Analytics şemasını insan onayı olmadan değiştirme.
- `ops/esikler.md`, `GAME_FACTORY.md` veya değişmez eşikleri değiştirme.
- Unity portuna, mevcut web game-feel kontrolü tamamlanmadan geçme.
- Büyük refactor veya yeni framework ekleme.

## Kod kalitesi

- Mevcut TypeScript/Babylon/React yapısını koru.
- Stale closure yaratma.
- `useEffect` cleanup'lerini koru.
- `window.setTimeout` kullanıyorsan gerekiyorsa cleanup/guard ekle.
- `selectedRef`, `removedRef`, `winRef` gibi ref'leri state ile tutarlı güncelle.
- Her tapte aynı objenin iki kere seçilmesini engelle.
- Eşleşen objeler mesh olarak disable edildiğinde tekrar seçilememeli.
- Level resetinde tüm mesh'ler, selection state'i ve tutorial state'i doğru başlangıç durumuna dönmeli.

## Doğrulama senaryoları

Aşağıdaki senaryoları kod incelemesi ve mümkünse browser/localhost testiyle doğrula:

1. İlk açılışta hiçbir obje seçili/beyaz görünmüyor.
2. İlk popup yalnız ilk level'da çıkıyor.
3. Farklı üç renge dokununca üçü de outline alıyor ve bar `3/7` oluyor.
4. Dördüncü/beşinci seçimlerle aynı renkten üçlü tamamlanınca eşleşen üç obje POP oluyor; diğer seçimler kalıyor.
5. Bar 6/7 olduğunda near-miss feedback geliyor.
6. Bar 7/7'de eşleşme yoksa fail modalı açılıyor.
7. Retry temiz bir level başlatıyor.
8. +1 Slot kapasiteyi 8'e çıkarıyor ve ikinci kez kullanılamıyor.
9. Win → Next Level sonrası öğretici tekrar açılmıyor.
10. Level ilerledikçe obje/tür sayısı planlı biçimde değişiyor.

## Dokümantasyon ve kapanış

- Uygulanan davranışı `web-prototype/README.md` ve gerekiyorsa `web-prototype/PLAN.md` içinde güncelle.
- Unity dokümanında kodla çelişen bir davranış varsa sessizce değiştirme; çelişkiyi raporla ve hangi dosyanın insan onayı gerektirdiğini yaz.
- `git diff` ve `git status` ile değişiklikleri kontrol et.
- `npm run build` çalıştır. Eğer mevcut `tsconfig.tsbuildinfo` veya `dist` izinleri engel olursa makine izinlerini değiştirme; `tsc --noEmit --incremental false` ve geçici `/tmp` outDir ile Vite build doğrulaması yap.
- Commit veya push yapma; yalnızca önerilen commit mesajını yaz.
- Son raporu Türkçe ver ve şu formatı kullan:

### Değişenler
- Dosya + kısa açıklama

### Doğrulama
- Çalıştırılan kontroller
- Başarılı/başarısız sonuç

### Kalan insan testi
- Tarayıcıda hangi akışlar oynanmalı

### Önerilen commit mesajı

`web: Toy Pile seçim barı ve game feel akışını düzelt`
