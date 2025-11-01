# OpenCV C# Projesi

Bu proje C# (.NET) ile OpenCV kullanımını öğrenmek için hazırlanmış basit örnekler içerir.

## Kullanılan Kütüphane

- **OpenCvSharp4**: OpenCV'nin C# için wrapper kütüphanesi
- .NET 8.0 veya üzeri gereklidir

## Kurulum

1. **Proje dosyalarını indirin** veya klonlayın

2. **NuGet paketlerini yükleyin** (otomatik olarak restore edilir):
   ```bash
   dotnet restore
   ```

   Veya Visual Studio'da:
   - Solution'a sağ tık → "Restore NuGet Packages"

3. **Gerekli paketler**:
   - `OpenCvSharp4` (ana kütüphane)
   - `OpenCvSharp4.runtime.win` (Windows runtime)

## Çalıştırma

Projeyi çalıştırmak için:

```bash
dotnet run
```

Program açıldığında bir menü görünecek ve hangi örneği çalıştırmak istediğinizi seçebilirsiniz:

```
=== OpenCV C# Örnekleri ===

1. Basit Örnek
2. Kamera Örneği
3. Görüntü İşleme Örnekleri
0. Çıkış

Seçiminiz:
```

## Örnekler

### 1. Basit Örnek
En basit OpenCV örneği. Siyah bir görüntü oluşturur ve üzerine şekiller çizer.

**Not:** Görüntüyü kapatmak için bir tuşa basın.

### 2. Kamera Örneği
Web kamerasından canlı görüntü alır ve gösterir. Orijinal ve gri tonlamalı görüntüleri yan yana gösterir.

**Not:** Çıkmak için 'q' tuşuna basın.

### 3. Görüntü İşleme Örnekleri
Çeşitli görüntü işleme tekniklerini gösterir:
- Şekil çizme (daire, dikdörtgen, çizgi)
- Renk dönüşümleri (BGR → Gri)
- Bulanıklaştırma (Gaussian Blur)
- Kenar tespiti (Canny Edge Detection)

## OpenCV ve OpenCvSharp Hakkında

OpenCV (Open Source Computer Vision Library), görüntü ve video işleme için kullanılan güçlü bir C++ kütüphanesidir. OpenCvSharp, bu kütüphaneyi C# için kullanılabilir hale getirir.

### Temel İşlevler (OpenCvSharp):
- **Görüntü Okuma**: `Cv2.ImRead()`
- **Görüntü Yazma**: `Cv2.ImWrite()`
- **Görüntü Gösterme**: `Cv2.ImShow()`, `Cv2.WaitKey()`
- **Kamera Erişimi**: `VideoCapture`
- **Görüntü İşleme**: Filtreleme, dönüşümler, tespit algoritmaları

### Önemli Sınıflar:
- `Mat`: Görüntü verisi (OpenCV'nin temel veri yapısı)
- `VideoCapture`: Kamera/video dosyası erişimi
- `Scalar`: Renk değerleri (BGR formatında)
- `Point`: 2D nokta koordinatları
- `Size`: Boyut bilgisi

### Öğrenme Kaynakları:
- [OpenCvSharp GitHub](https://github.com/shimat/opencvsharp)
- [OpenCvSharp Wiki](https://github.com/shimat/opencvsharp/wiki)
- [OpenCV Resmi Dökümanları](https://docs.opencv.org/)

## Sonraki Adımlar

1. Yüz tanıma (Face Detection)
2. Nesne takibi (Object Tracking)
3. Plaka okuma (License Plate Recognition)
4. Hareket tespiti (Motion Detection)
5. Görüntü okuma/yazma işlemleri

## Notlar

- Windows için `OpenCvSharp4.runtime.win` paketi gereklidir
- Linux için `OpenCvSharp4.runtime.ubuntu` gibi platform-specific paketler kullanılmalıdır
- Kamera erişimi için sisteminizde bir web kamerası olmalıdır

