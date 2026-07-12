# Release Checklist — "Toy Pile" (v1.0)

This checklist must be fully executed and validated before any production build (AAB or IPA) is submitted to Google Play Console or Apple App Store.

---

## 📲 1. SDKs & Configurations (Environment Prep)

- [ ] **Reklam Test Modu Kapatıldı mı? (Disable Ad Test Mode):**
  - IAdsProvider implementation within Unity Editor or config assets is switched from dummy/test setups to production credentials.
  - Test device IDs have been removed from the mediation dashboard.
- [ ] **ATT (App Tracking Transparency) ve GDPR/UMP Consent Akışı:**
  - Verify that the consent window pops up immediately on a clean boot.
  - Verify that no ad network initialization happens *before* the user gives consent.
- [ ] **Firebase Google-Services Konfigürasyonu:**
  - Ensure that `google-services.json` (Android) and `GoogleService-Info.plist` (iOS) are correctly placed in the project root/Assets and match the production Firebase project.

---

## 📊 2. Analytics & DebugView Verification

- [ ] **Event Schema Validation:**
  - Connect a test device with USB debugging enabled.
  - Run the CLI command:
    - Android: `adb shell setprop debug.firebase.analytics.app <package_name>`
    - iOS: Add `-FIRDebugEnabled` argument in Xcode Scheme.
  - Open Firebase Console → Analytics → **DebugView**.
  - Play through Level 1 & Level 2 and verify that the following events fire in real-time with correct snake_case parameters:
    - `session_start`
    - `level_start` (verify `attempt_no: 1`)
    - `level_complete` (verify `duration` and `moves`)
    - `ad_offer` (on shuffle or level completion)
    - `ad_shown`
    - `ad_reward` (upon rewarded completion)

---

## 💳 3. IAP Sandbox Validation

- [ ] **Sandbox Purchases Flow:**
  - On iOS, sign in with a Sandbox Tester Apple Account.
  - On Android, ensure the Google Account is registered as a License Tester in Play Console.
  - Trigger IAP Purchase for `remove_ads`:
    - Verify that the native purchase popup displays "Sandbox/Test Purchase".
    - Complete the purchase successfully.
    - Verify that interstitial ads are now completely disabled.
  - Trigger "Restore Purchases" (iOS-specific settings button):
    - Verify that `remove_ads` is successfully restored and active on a fresh launch.
  - Check Console logs for `iap_initiated` and `iap_purchase` analytics events.

---

## 🕹️ 4. 10 Minutes Device Play Test

- [ ] **Clean Installation:**
  - Uninstall previous builds. Install the release candidate build.
  - Verify default settings (Sound and Haptics are enabled by default, Streak is 0).
- [ ] **Performance & FPS check:**
  - Play continuously for 10 minutes.
  - Verify the frame rate stays steady at 60 FPS (especially during physics drop at level start).
  - Verify no memory leaks or excessive battery heating.
- [ ] **Game Loop Completion:**
  - Complete at least 5 levels to verify the **Breath Level (Nefes Seviyesi)** triggers on Level 5 (difficulty drop, lower object count).
  - Intentionally fail a level (fill the bar to 7/7 slots). Try "+1 Slot to Continue" rewarded video.
    - Verify the bar expands to 8 slots, and you can successfully complete the level.

---

## 📦 5. Build Pipeline & Store Settings

- [ ] **Build Configuration Check:**
  - Android: IL2CPP backend, ARM64 target architecture enabled (ARMv7 optional but ARM64 mandatory for Google Play). Output format set to **AAB (Android App Bundle)**.
  - iOS: Active signing certificate matches the target provisioning profile.
  - Target API level set to the minimum requirement of Google Play (API level 34+) and App Store (iOS 15+).
- [ ] **Version Code Increment:**
  - Ensure `Bundle Version Code` (Android) and `Build` (iOS) are incremented from the previous release.
- [ ] **Store Metadata Control:**
  - Store Title, Description, and Keywords match docs/ASO guidelines.
  - Privacy policy URL is active and links to a valid page.
  - App Store Review Guidelines compliance (No debugger/cheat keys active in production build).
