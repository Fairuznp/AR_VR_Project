# Panduan Integrasi Flutter WebView dengan Unity WebGL

**Proyek:** AR/VR WebGL — Unity Technical Test  
**Penulis:** Tim Pengembang  
**Versi Dokumen:** 1.0  
**Tanggal:** Mei 2026

---

## Daftar Isi

1. [Gambaran Umum](#1-gambaran-umum)
2. [Konfigurasi Paket Flutter](#2-konfigurasi-paket-flutter)
3. [Konfigurasi Platform Native](#3-konfigurasi-platform-native)
4. [Implementasi WebView di Flutter](#4-implementasi-webview-di-flutter)
5. [Komunikasi Flutter ↔ Unity](#5-komunikasi-flutter--unity)
6. [Izin Kamera (Fitur AR)](#6-izin-kamera-fitur-ar)
7. [Izin Gyroscope (Fitur VR)](#7-izin-gyroscope-fitur-vr)
8. [Penanganan Kesalahan Umum](#8-penanganan-kesalahan-umum)

---

## 1. Gambaran Umum

Aplikasi Unity WebGL yang telah di-*build* akan diakses melalui **Flutter WebView**. Proses komunikasi antara Flutter dan Unity dilakukan melalui **JavaScript bridge** yang disediakan oleh Unity WebGL runtime.

### Alur Arsitektur

```
Flutter App
  └── WebViewController
        └── WebView (browser engine)
              └── Unity WebGL Runtime
                    ├── AR Scene (Zappar SDK)
                    └── VR Scene (Gyroscope + 360°)
```

### Prasyarat
- Flutter SDK **3.x** ke atas
- Package `webview_flutter` **^4.x**
- URL WebGL yang diakses melalui **HTTPS** (wajib untuk akses kamera dan gyroscope)

---

## 2. Konfigurasi Paket Flutter

### 2.1 Tambahkan Dependensi

Tambahkan baris berikut pada berkas `pubspec.yaml`:

```yaml
dependencies:
  flutter:
    sdk: flutter
  webview_flutter: ^4.4.0
```

Kemudian jalankan perintah berikut untuk mengunduh paket:

```bash
flutter pub get
```

---

## 3. Konfigurasi Platform Native

### 3.1 Android — `AndroidManifest.xml`

Tambahkan izin berikut pada berkas `android/app/src/main/AndroidManifest.xml`:

```xml
<!-- Izin kamera untuk fitur AR -->
<uses-permission android:name="android.permission.CAMERA" />
<uses-feature android:name="android.hardware.camera" android:required="true" />

<!-- Izin internet untuk memuat WebGL -->
<uses-permission android:name="android.permission.INTERNET" />
```

Pastikan atribut `android:usesCleartextTraffic` tidak aktif (gunakan HTTPS):

```xml
<application
    android:hardwareAccelerated="true"
    ...>
```

### 3.2 iOS — `Info.plist`

Tambahkan deskripsi izin pada berkas `ios/Runner/Info.plist`:

```xml
<!-- Izin kamera untuk fitur AR -->
<key>NSCameraUsageDescription</key>
<string>Kamera digunakan untuk mendeteksi marker gambar pada fitur Augmented Reality.</string>

<!-- Izin motion/gyroscope (opsional, ditangani oleh browser) -->
<key>NSMotionUsageDescription</key>
<string>Sensor gerak digunakan untuk mengontrol tampilan Virtual Reality 360°.</string>
```

---

## 4. Implementasi WebView di Flutter

### 4.1 Kode Lengkap Widget WebView

```dart
import 'package:flutter/material.dart';
import 'package:webview_flutter/webview_flutter.dart';

class UnityWebViewPage extends StatefulWidget {
  const UnityWebViewPage({super.key});

  @override
  State<UnityWebViewPage> createState() => _UnityWebViewPageState();
}

class _UnityWebViewPageState extends State<UnityWebViewPage> {
  late final WebViewController _controller;
  bool _isLoading = true;

  /// URL aplikasi Unity WebGL yang sudah di-deploy (wajib HTTPS)
  static const String _webglUrl = 'https://your-domain.netlify.app';

  @override
  void initState() {
    super.initState();
    _initWebView();
  }

  void _initWebView() {
    _controller = WebViewController()
      // Aktifkan JavaScript (wajib untuk Unity WebGL)
      ..setJavaScriptMode(JavaScriptMode.unrestricted)
      // Izinkan media autoplay tanpa gesture (diperlukan untuk AR camera)
      ..setMediaPlaybackRequiresUserGesture(false)
      // Tangani navigasi
      ..setNavigationDelegate(
        NavigationDelegate(
          onPageStarted: (_) => setState(() => _isLoading = true),
          onPageFinished: (_) => setState(() => _isLoading = false),
          onWebResourceError: (error) {
            debugPrint('[WebView] Error: ${error.description}');
          },
        ),
      )
      // Tambahkan channel untuk menerima pesan dari Unity
      ..addJavaScriptChannel(
        'FlutterBridge',
        onMessageReceived: (message) {
          _handleUnityMessage(message.message);
        },
      )
      ..loadRequest(Uri.parse(_webglUrl));
  }

  /// Menangani pesan yang dikirim dari Unity ke Flutter
  void _handleUnityMessage(String message) {
    debugPrint('[Unity → Flutter] $message');
    // Contoh: 'scene:AR', 'scene:VR', 'scene:MainMenu'
    if (message.startsWith('scene:')) {
      final scene = message.split(':').last;
      debugPrint('Unity berpindah ke scene: $scene');
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Stack(
        children: [
          WebViewWidget(controller: _controller),
          if (_isLoading)
            const Center(child: CircularProgressIndicator()),
        ],
      ),
    );
  }
}
```

### 4.2 Pengaturan User-Agent (Khusus iOS)

Pada perangkat iOS, pastikan User-Agent dikonfigurasi agar browser mengenali perangkat sebagai mobile:

```dart
_controller = WebViewController()
  ..setUserAgent(
    'Mozilla/5.0 (iPhone; CPU iPhone OS 16_0 like Mac OS X) '
    'AppleWebKit/605.1.15 (KHTML, like Gecko) Mobile/15E148',
  )
  // ... konfigurasi lainnya
```

---

## 5. Komunikasi Flutter ↔ Unity

Unity WebGL mengekspos instance global `window.uarGameInstance` yang dapat diakses melalui JavaScript setelah proses loading selesai.

### 5.1 Flutter → Unity (Mengirim Perintah)

Gunakan metode `runJavaScript()` untuk mengirim perintah ke Unity:

```dart
/// Berpindah ke scene AR dari Flutter
Future<void> goToARScene() async {
  await _controller.runJavaScript('''
    if (window.uarGameInstance) {
      window.uarGameInstance.SendMessage('UIManager', 'GoToAR', '');
    }
  ''');
}

/// Berpindah ke scene VR dari Flutter
Future<void> goToVRScene() async {
  await _controller.runJavaScript('''
    if (window.uarGameInstance) {
      window.uarGameInstance.SendMessage('UIManager', 'GoToVR', '');
    }
  ''');
}

/// Kembali ke Main Menu dari Flutter
Future<void> goToMainMenu() async {
  await _controller.runJavaScript('''
    if (window.uarGameInstance) {
      window.uarGameInstance.SendMessage('UIManager', 'GoToMainMenu', '');
    }
  ''');
}
```

**Format SendMessage:**

```
SendMessage(NamaGameObject, NamaMethod, Parameter)
```

| Parameter | Nilai yang Valid | Keterangan |
|---|---|---|
| `NamaGameObject` | `'UIManager'` | Nama GameObject di scene Unity |
| `NamaMethod` | `'GoToAR'` / `'GoToVR'` / `'GoToMainMenu'` | Nama method public di script Unity |
| `Parameter` | `''` | String kosong jika tidak ada data |

### 5.2 Unity → Flutter (Menerima Event)

Di sisi Unity (C#), gunakan `Application.ExternalCall` untuk mengirim pesan ke Flutter:

```csharp
// Contoh penggunaan di script C# Unity
// Beritahu Flutter bahwa scene sudah berhasil berganti
Application.ExternalCall("sendToFlutter", "scene:VR");
```

Di sisi Flutter, tambahkan JavaScript channel dengan nama yang sesuai:

```dart
_controller.addJavaScriptChannel(
  'sendToFlutter',
  onMessageReceived: (JavaScriptMessage message) {
    debugPrint('[Unity → Flutter] Pesan diterima: ${message.message}');
    // Lakukan aksi berdasarkan pesan, misalnya update state UI
  },
);
```

### 5.3 Memeriksa Status Loading Unity

Gunakan fungsi berikut untuk memastikan Unity sudah selesai memuat sebelum mengirim perintah:

```dart
/// Mengembalikan true jika Unity WebGL sudah selesai dimuat
Future<bool> isUnityReady() async {
  final result = await _controller.runJavaScriptReturningResult(
    'window.uarGameInstance !== undefined ? "true" : "false"',
  );
  return result.toString().contains('true');
}

/// Contoh penggunaan dengan polling
Future<void> waitForUnityThenNavigate() async {
  for (int i = 0; i < 30; i++) {
    if (await isUnityReady()) {
      await goToARScene();
      return;
    }
    await Future.delayed(const Duration(seconds: 1));
  }
  debugPrint('[WebView] Unity tidak kunjung siap dalam 30 detik.');
}
```

---

## 6. Izin Kamera (Fitur AR)

### Cara Kerja
Kamera AR diakses melalui **Zappar SDK** yang memanggil `getUserMedia()` dari browser API. Browser akan menampilkan dialog izin kamera kepada pengguna secara otomatis.

### Syarat Wajib
| Syarat | Keterangan |
|---|---|
| **HTTPS** | Akses kamera hanya diizinkan pada koneksi HTTPS. Koneksi HTTP akan diblokir oleh browser. |
| **User Gesture** | Dialog izin hanya muncul setelah ada interaksi dari pengguna (tap/klik). |

### Konfigurasi WebView untuk Kamera (Android)

```dart
// Pada Android, izin kamera perlu di-grant secara programatik
_controller = WebViewController()
  ..setJavaScriptMode(JavaScriptMode.unrestricted)
  ..setMediaPlaybackRequiresUserGesture(false)
  // Untuk webview_flutter v4+, izin ditangani oleh platform secara otomatis
  // jika AndroidManifest.xml sudah dikonfigurasi dengan benar
```

---

## 7. Izin Gyroscope (Fitur VR)

### Android
DeviceOrientation API bekerja secara **otomatis** di Android tanpa memerlukan izin tambahan.

### iOS 13 ke Atas
iOS mengharuskan izin gyroscope diminta melalui **interaksi pengguna**. Hal ini sudah ditangani secara otomatis oleh berkas `GyroscopeBridge.jslib` di dalam project Unity:

1. Saat pengguna memasuki scene VR, sebuah overlay tombol **"Enable Gyroscope"** akan muncul
2. Setelah pengguna menekan tombol tersebut, browser iOS akan menampilkan dialog izin `DeviceOrientationEvent`
3. Apabila izin diberikan, gyroscope akan aktif dan kamera VR akan mengikuti orientasi perangkat

### Fallback
Apabila gyroscope tidak tersedia atau izin ditolak, pengguna tetap dapat menggerakkan kamera VR dengan cara **menggeser jari** di layar (*touch drag*).

---

## 8. Penanganan Kesalahan Umum

| Masalah | Penyebab | Solusi |
|---|---|---|
| Kamera AR tidak muncul | Akses melalui HTTP bukan HTTPS | Pastikan URL menggunakan protokol `https://` |
| Gyroscope tidak merespons (iOS) | Izin belum diberikan | Pastikan overlay izin gyroscope muncul dan pengguna menekan tombol izin |
| Unity tidak memuat (`SendMessage` gagal) | Unity belum selesai loading | Gunakan `isUnityReady()` sebelum mengirim perintah |
| Layar hitam di WebView | Hardware acceleration dinonaktifkan | Pastikan `android:hardwareAccelerated="true"` di `AndroidManifest.xml` |
| Media tidak autoplay | Kebijakan autoplay browser | Set `setMediaPlaybackRequiresUserGesture(false)` pada WebViewController |

---

## Referensi

- [webview_flutter — pub.dev](https://pub.dev/packages/webview_flutter)
- [Unity WebGL — SendMessage Documentation](https://docs.unity3d.com/Manual/webgl-interactingwithbrowserscripting.html)
- [DeviceOrientationEvent — MDN Web Docs](https://developer.mozilla.org/en-US/docs/Web/API/DeviceOrientationEvent)
- [getUserMedia — MDN Web Docs](https://developer.mozilla.org/en-US/docs/Web/API/MediaDevices/getUserMedia)
