PROYEK AR P2 - VERSI SATU KLIK
================================

Project ini dibuat dari starter project P1 yang kamu unggah dan sudah ditambahkan
pembuat scene P2 satu klik.

CARA PALING SINGKAT
1. Extract ZIP ini.
2. Buka Unity Hub > Add > Add project from disk.
3. Pilih folder AR_Lanjut_P1_Unity (folder yang berisi Assets, Packages, ProjectSettings).
4. Buka project menggunakan Unity 2021.3 LTS. Tunggu Package Manager selesai.
5. Di Unity Editor, klik menu:
   AR P2 > BUAT SCENE P2 SIAP BUILD (KLIK SEKALI)
6. Tunggu sampai muncul pesan "AR P2 Siap".
7. Buka Edit > Project Settings > XR Plug-in Management > Android.
   Pastikan Google ARCore dicentang.
8. Hubungkan HP Android yang mendukung ARCore, aktifkan USB Debugging.
9. File > Build Settings > Android > Build And Run.
   Nama APK: AR_P2_Diagnostik.apk

YANG DIBUAT OTOMATIS
- AR Session
- XR Origin dan AR Camera
- AR Plane Manager, AR Point Cloud Manager, AR Raycast Manager
- Objek kubus P1 (tap untuk meletakkan)
- Canvas dan panel diagnostik P2
- FPS, AR Session state, failure reason, posisi/rotasi kamera, jumlah plane
- Build Settings diarahkan ke scene P2_TrackingDiagnosticsScene

CATATAN
- Ini project Unity, bukan APK siap instal. Unity harus membangun APK di komputer kamu.
- Pengaktifan ARCore di XR Plug-in Management dan kompatibilitas HP tetap harus dipastikan.
- Build pertama mungkin perlu mengunduh paket dan memerlukan waktu.
- Jika menu AR P2 belum muncul, tunggu compile selesai dan periksa Console untuk error merah.
- Versi Editor yang tercatat dalam project adalah Unity 2021.3.45f1; Unity 2021.3 LTS disarankan.
