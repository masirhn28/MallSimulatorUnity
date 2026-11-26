# MALL SIMULATOR — Unity Cloud Build Starter

Proyek fondasi Unity 3D First Person untuk Android. Disiapkan untuk alur HP-only:
Poco C71 -> GitHub -> Unity Build Automation -> APK/AAB.

## Versi dan target
- Unity 2022.3 LTS (auto-detect dari ProjectVersion.txt).
- Android, Landscape.
- Package ID: `com.studiokamu.mallsimulator`.
- Prototipe memakai primitive bawaan Unity, tanpa aset eksternal.

## Penting: scene dibuat otomatis oleh cloud build
Build Automation menjalankan `MallCloudBuildHooks.PreExport` sebelum build.
Atur Advanced Settings > Script Hooks > Pre-Export Method ke:
`MallCloudBuildHooks.PreExport`
Metode tersebut membuat `Assets/Scenes/MallMain.unity` dan mendaftarkannya ke Build Settings.

Untuk membuat scene dari Unity Editor (jika suatu saat ada akses Editor):
Tools > Mall Simulator > Build Starter Scene.

## Kontrol
- PC Editor: WASD + mouse, E untuk interaksi.
- Android: joystick kiri untuk bergerak, geser sisi kanan untuk melihat, tombol INTERAKSI untuk kasir.

## Cara upload dari HP
1. Ekstrak ZIP di HP.
2. Buka github.com di Chrome dan login.
3. Buat repository baru bernama `mall-simulator-unity` (Public atau Private).
4. Upload isi folder proyek ke root repository. Pastikan `Assets`, `Packages`, `ProjectSettings` ada langsung di root, bukan tersarang dalam folder lain.
5. Commit ke branch `main`.

## Unity Build Automation
1. Login ke Unity Dashboard: https://cloud.unity.com/
2. Buat/ pilih organisasi dan project.
3. Buka DevOps > Build Automation.
4. Settings > Source Control: hubungkan GitHub, pilih repository `mall-simulator-unity`, branch `main`.
5. Configurations > Quick target setup > Android.
6. Unity version: 2022.3.62f1 (atau versi LTS yang cocok dengan ProjectVersion).
7. Advanced Settings:
   - Pre-Export Method: `MallCloudBuildHooks.PreExport`
   - Build target Android.
   - Untuk tes awal, buat APK.
   - Untuk Play Store nanti, aktifkan Build App Bundles (.aab) dan Gradle.
8. Simpan konfigurasi, lalu jalankan Build dari Build History.
9. Jika sukses, unduh artifact APK ke Poco C71 dan instal untuk tes.

## Android signing
- APK tes bisa menggunakan konfigurasi signing debug/default dari layanan.
- Untuk AAB rilis Play Store, siapkan upload keystore dan simpan password secara aman di Credentials/keystore Unity Build Automation.
- Jangan pernah mengirim password atau keystore privat di chat atau repository publik.

## Batasan prototipe
Ini belum versi final Play Store. Sistem kasir masih transaksi simulasi; NPC masih mannequin dekoratif; toko, inventori, stok, AI pengunjung, save/load, audio, animasi, optimasi, privacy policy, dan pengujian kompatibilitas masih perlu dikerjakan.
