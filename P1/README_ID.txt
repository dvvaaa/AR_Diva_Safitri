PROYEK UNITY - PRAKTIKUM AR LANJUT PERTEMUAN 1
================================================

Isi proyek mengikuti modul "P1 - Pengantar AR Tingkat Lanjut.pdf":
- AR Session dan XR Origin (kamera AR / pelacakan 6-DoF)
- AR Plane Manager untuk deteksi bidang datar
- AR Point Cloud Manager untuk data titik ciri
- AR Raycast Manager dan TapToPlaceObject untuk meletakkan/memindahkan kubus 3D 10 cm
- Target Android dengan AR Foundation 5.x dan ARCore XR Plugin 5.x
- .gitignore untuk mengecualikan Library, Temp, Obj, APK, dan file cache

CARA MEMBUKA
1. Ekstrak ZIP ini.
2. Buka Unity Hub > Add > Add project from disk.
3. Pilih folder AR_Lanjut_P1_Unity (folder yang berisi Assets, Packages, dan ProjectSettings).
4. Gunakan Unity 2021.3 LTS. Tunggu Package Manager menyelesaikan pengunduhan paket.
5. Setelah Editor terbuka, pilih menu AR Praktikum P1 > Buat Scene AR Otomatis.
   Scene Assets/Scenes/AR_P1.unity akan dibuat dan dimasukkan ke Build Settings.
6. Buka Edit > Project Settings > XR Plug-in Management > Android, lalu aktifkan Google ARCore.
   Jika tab Android belum tersedia, pasang XR Plug-in Management melalui Package Manager.
7. Di Player Settings > Android:
   - Graphics APIs: nonaktifkan Auto Graphics API jika perlu, hapus Vulkan, sisakan OpenGLES3.
   - Minimum API Level: Android 8.0 / API 26 (atau sesuai modul minimal API 24).
   - Scripting Backend: IL2CPP; Target Architectures: ARM64.
8. Pastikan HP mendukung Google Play Services for AR (ARCore), aktifkan USB Debugging,
   sambungkan HP, lalu File > Build Settings > Android > Build And Run.

CARA UJI
- Jalankan aplikasi di HP Android.
- Arahkan kamera ke lantai bertekstur dan gerakkan perlahan sampai bidang terdeteksi.
- Sentuh layar pada bidang yang terdeteksi untuk meletakkan kubus biru 10 cm.
- Sentuh titik lain pada bidang untuk memindahkan kubus.

CATATAN PENTING
- Ini adalah starter project Unity yang berisi skrip dan pembuat scene otomatis, bukan APK siap pasang.
- Scene dan prefab dibuat oleh menu editor saat proyek dibuka; Unity harus mengunduh paket AR Foundation/ARCore.
- Visualisasi bidang disediakan melalui prefab ARPlaneMeshVisualizer. AR Point Cloud Manager disiapkan
  untuk tracking point cloud; visualisasi titik bawaan dapat ditambahkan dari prefab AR Default Point Cloud
  melalui menu GameObject > XR pada versi Unity/AR Foundation yang menyediakannya.
- Pengaktifan loader ARCore pada XR Plug-in Management tetap perlu diverifikasi di Editor.
- Build dan uji akhir wajib dilakukan pada perangkat Android fisik yang mendukung ARCore.
