# AR/VR WebGL — Unity Technical Test
### PT. Indrayata Architecture Construction

[![Platform](https://img.shields.io/badge/Platform-WebGL-blue)](https://unity.com)
[![Unity](https://img.shields.io/badge/Unity-2022.3%20LTS-black)](https://unity.com)
[![AR](https://img.shields.io/badge/AR-Zappar%20SDK-orange)](https://zappar.com)

---

## Deskripsi Proyek

Proyek ini merupakan implementasi aplikasi **Augmented Reality (AR)** dan **Virtual Reality (VR) 360°** berbasis **Unity WebGL**, yang dirancang untuk berjalan di dalam browser mobile melalui Flutter WebView.

Aplikasi ini dikembangkan sebagai **Technical Test** rekrutmen pengembang AR/VR pada **PT. Indrayata Architecture Construction**.

---

## Fitur Utama

### Augmented Reality (AR)
- Deteksi **marker gambar** secara real-time menggunakan kamera perangkat
- Menampilkan model 3D **bangunan/rumah** di atas marker yang terdeteksi
- **Rotasi objek** dengan satu jari (drag)
- **Zoom** dengan dua jari (pinch)
- **Double tap** untuk mereset posisi objek
- Didukung oleh **Zappar SDK**

### Virtual Reality 360° (VR)
- Tampilan lingkungan panoramik **360°** berbasis sphere environment
- Kontrol kamera menggunakan **Gyroscope** perangkat (orientasi otomatis)
- **Touch drag** sebagai fallback jika gyroscope tidak tersedia
- Tombol **Reset View** untuk kembali ke posisi awal
- Toggle gyroscope **on/off**

---

## Arsitektur Scene

```
MainMenu
├── [Tombol] Lihat AR  →  Scene: ARScene
└── [Tombol] Lihat VR  →  Scene: VRScene

ARScene (Augmented Reality)
├── Zappar Camera (kamera AR + marker tracker)
├── Model 3D [ObjectRotator — drag, pinch, auto-rotate]
└── [Tombol] Kembali  →  MainMenu

VRScene (Virtual Reality 360°)
├── Main Camera [VRCameraController — gyroscope + touch drag]
├── VR360Sphere [VRSphere360 — panoramic sphere]
└── UI: Reset View | Toggle Gyro | Kembali → MainMenu
```

---

## Struktur Folder

```
ar-vr-assigment/
├── Assets/
│   ├── Models/             ← Model 3D (FBX, textures)
│   ├── Plugins/WebGL/      ← Bridge JavaScript untuk gyroscope iOS
│   ├── Resource/           ← Material & Sprite UI
│   ├── Scenes/             ← Scene Unity (MainMenu, ARScene, VRScene)
│   ├── Scripts/
│   │   ├── AR/             ← Script khusus scene AR
│   │   ├── Common/         ← Script shared (navigasi scene)
│   │   └── VR/             ← Script khusus scene VR
│   ├── StreamingAssets/    ← File marker AR (.zpt)
│   └── WebGLTemplates/     ← Template HTML WebGL (Zappar)
├── docs/                   ← Dokumentasi teknis
│   └── flutter-webview-integration.md
├── Markers/                ← Gambar marker AR (untuk dicetak/ditampilkan)
│   └── README.md
└── README.md               ← File ini
```

---

## Persyaratan & Build

### Kebutuhan Sistem
| Komponen | Versi |
|---|---|
| Unity | 2022.3 LTS |
| Platform Build | WebGL |
| Zappar Unity SDK | Terpasang |

### Langkah Build WebGL
1. Buka project di Unity 2022.3
2. Buka **File → Build Settings → WebGL**
3. Tambahkan scene sesuai urutan: `MainMenu` → `ARScene` → `VRScene`
4. Buka **Player Settings:**
   - Compression Format: `Disabled`
   - ✅ Centang `Decompression Fallback`
   - WebGL Template: pilih `Zappar`
5. Klik **Build**

---

## Dokumentasi Teknis

Lihat folder [`docs/`](./docs/) untuk dokumentasi lengkap:

| Dokumen | Keterangan |
|---|---|
| [`flutter-webview-integration.md`](./docs/flutter-webview-integration.md) | Panduan integrasi dengan Flutter WebView |

---

## Marker AR

File gambar marker untuk keperluan demo tersimpan di folder [`Markers/`](./Markers/).
Marker harus dicetak atau ditampilkan di layar untuk menguji fitur AR.

---

## Teknologi yang Digunakan

| Teknologi | Fungsi |
|---|---|
| Unity 2022.3 LTS | Game engine & rendering |
| WebGL | Target platform browser |
| Zappar SDK | AR marker tracking |
| C# (MonoBehaviour) | Logika aplikasi |
| JavaScript (.jslib) | Bridge Unity ↔ Browser API |
| Flutter WebView | Host aplikasi di mobile |
