# Mobil Cihazda Test Rehberi

Toy Pile projesini Android ve iOS cihazlarda test etmek için adım adım rehber.

---

## 1. Android Cihazda Test (Önerilen — En Hızlı Yol)

### Ön Hazırlık (bir kere yapılır)

1. **Developer Options aç:**
   - Settings → About Phone → "Build Number"a **7 kez** dokun
   - "You are now a developer!" mesajı çıkacak

2. **USB Debugging aç:**
   - Settings → Developer Options → **USB Debugging** → Enable
   - (Bazı cihazlarda: "Install via USB" da açılmalı)

3. **Unity'de Android SDK kur:**
   - Unity Hub → Installs → Unity sürümünün yanında ⚙ → Add Modules
   - **Android Build Support** + **Android SDK & NDK** + **OpenJDK** işaretle → Install

### Her Test İçin

1. **Build Target değiştir:**
   - File → Build Settings → **Android** → Switch Platform
   - (İlk seferde birkaç dakika sürer)

2. **Telefonu USB ile bağla:**
   - USB kabloyu tak
   - Telefonda "USB Debugging izni" popup'ı çıkarsa **Allow** / **Always allow** de

3. **Build And Run:**
   - File → Build Settings → **Build And Run**
   - `.apk` dosyası oluşturulur ve cihaza otomatik yüklenir
   - İlk build ~3-5 dakika, sonraki build'ler ~1-2 dakika

4. **Oyunu test et:**
   - Uygulama cihazda otomatik açılır
   - Portre oryantasyonu kontrol et (yataya dönmemeli)
   - Tile'lara dokunarak etkileşimi test et
   - Safe area: notch/çentik altında UI kesilmiyor mu?

### Hızlı İterasyon: Unity Remote 5

Build yapmadan dokunmatik girdiyi test etmek için:

1. Google Play'den **Unity Remote 5** kur (ücretsiz)
2. Unity Editor → Edit → Project Settings → Editor → Device → **Any Android Device**
3. Telefonu USB ile bağla, Unity Remote 5 uygulamasını aç
4. Unity'de **Play** butonuna bas
5. Editor ekranı telefonuna yansır, dokunmatik girdi Editor'e gider

> ⚠️ **Not:** Unity Remote 5 düşük çözünürlükte yayın yapar.
> Performans testi ve gerçek görsel kalite için **Build And Run** kullan.

---

## 2. iOS Cihazda Test

### Gereksinimler

- **macOS** + **Xcode** kurulu (App Store'dan ücretsiz)
- Apple ID (ücretsiz yeterli, 7 gün sınırı var)
- USB-C / Lightning kablo

### Adımlar

1. **Build Target değiştir:**
   - File → Build Settings → **iOS** → Switch Platform

2. **Unity'den Build al:**
   - File → Build Settings → **Build**
   - Bir klasör seç → Unity Xcode projesi oluşturur

3. **Xcode'da aç:**
   - Oluşan `.xcodeproj` dosyasını Xcode ile aç
   - Signing & Capabilities → Team → Apple ID'ni seç
   - Bundle Identifier → `com.nazim.toypile`

4. **Cihaza yükle:**
   - iPhone'u USB ile bağla
   - Xcode'da cihazını seç → ▶ Run
   - İlk seferde iPhone'da: Settings → General → VPN & Device Management → Trust

> ⚠️ **Ücretsiz hesapla:** Uygulama 7 gün sonra sona erer, tekrar yüklemen gerekir.
> Apple Developer Program ($99/yıl) alırsan bu sınır kalkar.

---

## 3. Build Ayarları Kontrol Listesi

Her build öncesi kontrol et:

### Android
- [ ] Scripting Backend: **IL2CPP** (Player Settings → Other)
- [ ] Target Architectures: **ARM64** ✓ (ARMv7 kapalı)
- [ ] Minimum API Level: **26** (Android 8.0)
- [ ] Package Name: `com.nazim.toypile` (boş olmamalı!)
- [ ] Build System: **Gradle**

### iOS
- [ ] Target minimum iOS version: **15.0**
- [ ] Architecture: **ARM64**
- [ ] Signing Team: seçili
- [ ] Bundle Identifier: `com.nazim.toypile`

### Ortak
- [ ] Default Orientation: **Portrait**
- [ ] Allowed Orientations: Sadece Portrait ✓
- [ ] Product Name: `Toy Pile`

---

## 4. Performans Test Kontrolleri

Cihazda test ederken şunlara dikkat et:

| Kontrol | Hedef | Nasıl ölçülür |
|---|---|---|
| FPS | **≥ 60 fps** (en az 30) | Unity Profiler veya cihazda FPS counter |
| Bellek kullanımı | **< 300 MB** | Unity Profiler → Memory |
| Batarya ısınması | Ilık, sıcak değil | 10 dk oynadıktan sonra cihazı kontrol et |
| Yükleme süresi | **< 3 saniye** | Uygulama açılışından oyun ekranına |
| Touch response | **Anında** | Tile'a dokunduğunda gecikme olmamalı |

### Unity Profiler ile Cihaz Bağlantısı

1. Build Settings → **Development Build** ✓
2. Build Settings → **Autoconnect Profiler** ✓
3. Build And Run
4. Window → Analysis → Profiler → cihazı seç
5. CPU, GPU, Memory grafiklerini izle

---

## 5. Yaygın Sorunlar ve Çözümleri

| Sorun | Olası Neden | Çözüm |
|---|---|---|
| "No Android devices found" | USB Debugging kapalı | Developer Options'tan aç |
| Build hata veriyor | SDK/NDK eksik | Unity Hub → Add Modules |
| Ekran yataya dönüyor | Orientation ayarı yanlış | Player Settings → Portrait |
| UI elemanlar kesilmiş | Safe area yok | `SafeAreaFitter` ekle |
| Dokunma çalışmıyor | Collider/Raycast sorunu | Physics2D Raycast kontrol et |
| Çok yavaş / kasıyor | Development Build açık | Release build al (Development ✗) |
| Siyah ekran | Sahne Build Settings'te yok | Build Settings → sahneleri ekle |
| "Unable to install APK" | Eski versiyon yüklü | Cihazdan eski uygulamayı sil |

---

## 6. Test Rutini (Her Büyük Değişiklik Sonrası)

1. **Editor'de** Play modunda hızlı kontrol (~1 dk)
2. **Unity Remote 5** ile dokunma testi (~2 dk)
3. **Build And Run** ile gerçek cihaz testi (~5-10 dk):
   - 3 seviye oyna (win + fail + win)
   - Booster butonlarını dene
   - Settings'e gir/çık
   - Uygulamayı arka plana at / geri getir
   - 5 dakika boş bırak (bellek sızıntısı kontrolü)

---

## 7. Faydalı Kısayollar

| İşlem | Kısayol/Komut |
|---|---|
| Android bağlantı kontrolü | Terminal: `adb devices` |
| APK manuel yükleme | `adb install -r build.apk` |
| Logcat izleme | `adb logcat -s Unity` |
| Ekran kaydı | `adb shell screenrecord /sdcard/test.mp4` |
| Ekran görüntüsü | `adb shell screencap /sdcard/screenshot.png` |
