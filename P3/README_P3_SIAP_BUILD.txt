PROYEK UNITY P1 + P2 + P3 - RENDERING DAN SHADER AR
====================================================

DASAR PROYEK: P2_Unity.zip yang kamu unggah.
VERSI UNITY: 2021.3.45f1 (lihat ProjectSettings/ProjectVersion.txt)

YANG SUDAH DIGABUNGKAN
- Seluruh struktur proyek P2 (AR Foundation 5.1.5, ARCore XR Plugin 5.1.5,
  XR Origin, AR Session, Tap-to-Place, dan monitor tracking P2).
- Shader ARShadowReceiver dan DepthMask.
- Material M_ShadowPlane dan M_DepthMask.
- ARLightEstimator untuk mengikuti estimasi cahaya kamera.
- Menu pembuat scene P3 satu klik.

CARA MENJALANKAN
1. Ekstrak ZIP ini sampai terlihat folder AR_Lanjut_P1_Unity.
2. Buka Unity Hub > Add > Add project from disk.
3. Pilih folder AR_Lanjut_P1_Unity (folder yang memiliki Assets, Packages,
   ProjectSettings), gunakan Unity 2021.3.45f1.
4. Tunggu Unity selesai mengunduh paket dan kompilasi script.
5. Klik menu AR P3 > BUAT SCENE P3 SIAP BUILD (KLIK SEKALI).
6. Tunggu dialog "AR P3 Siap".
7. Buka Edit > Project Settings > XR Plug-in Management > Android.
   Aktifkan Google ARCore. Jika belum tersedia, instal XR Plug-in Management.
8. Pastikan Android Build Support, Android SDK & NDK Tools, dan OpenJDK
   sudah terpasang pada Unity Hub untuk versi Editor tersebut.
9. File > Build Settings > Android > Switch Platform jika belum Android.
10. Hubungkan HP Android yang mendukung ARCore, aktifkan USB Debugging,
    lalu klik Build And Run.

PENGUJIAN DI HP
- Arahkan kamera ke lantai/meja yang memiliki tekstur dan pencahayaan cukup.
- Gerakkan HP perlahan sampai bidang terdeteksi.
- Sentuh bidang untuk menempatkan kubus virtual.
- Directional Light memakai ARLightEstimator.
- Material shadow receiver diterapkan pada prefab visual bidang AR.
- DepthMask_Demo berada di Hierarchy dalam keadaan nonaktif. Aktifkan manual
  hanya untuk demonstrasi occlusion antar-objek virtual.

CATATAN PENTING
- Scene P3 dibuat otomatis ketika menu satu klik dijalankan di Unity Editor;
  file scene belum dapat dihasilkan/diuji di luar Unity Editor.
- Build And Run tetap memerlukan Unity Editor, modul Android Build Support,
  ARCore aktif, kabel/USB debugging, serta HP yang kompatibel ARCore.
- Shader yang disertakan menggunakan Built-in Render Pipeline. Jangan ubah
  proyek ke URP tanpa mengonversi shader.
- DepthMask ini adalah demonstrasi mask geometri manual untuk occlusion objek
  virtual, bukan deteksi otomatis benda fisik.
- Shadow receiver bergantung pada dukungan pencahayaan/shadow perangkat dan
  pengaturan material/plane; verifikasi hasil visual di HP.
