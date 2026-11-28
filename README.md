# 👁️ FaceRecognition — OpenCV ile Yüz Algılama ve Tanıma

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![OpenCV](https://img.shields.io/badge/OpenCvSharp-4.10-5C3EE8?style=for-the-badge&logo=opencv&logoColor=white)

> Kamerayı aç, yüzün yeşil bir kutuya girsin, üstünde de adın yazsın. 🟩

Kameradan ya da bir resimden gelen görüntüde yüzleri **Haar Cascade** ile buluyor, benim oluşturduğum küçük yerel örnek kümesiyle **LBPH** modelini eğitip kimin yüzü olduğunu tahmin ediyor. Bilgisayarlı görüye ilk ciddi adımım oldu. YMH 219 Nesne Tabanlı Programlama dersi için geliştirdim.

![Yüz tanıma](screenshots/tanima.png)

> 🔒 **Kapsam:** Bu uygulama yalnızca ders kapsamında, **yerel ve gönüllü** örneklerle kullanılmak için. Örnekler sadece bilgisayarda kalıyor, hiçbir yere gönderilmiyor.

## ✨ Neler yapabiliyor?

- 📷 **Kamera Başlat / Durdur** ve 🖼️ **Görüntü Seç** (jpg, png, bmp)
- 🟩 Algılanan her yüz dikdörtgenle işaretleniyor, aynı karedeki birden fazla yüz dahil
- 🏷️ Tahmin edilen **etiket** ve **güven skoru** yüzün hemen üstünde
- 🧑‍🏫 Basit **eğitim ekranı:** etiket yaz → örnek kaydet → modeli eğit
- 📊 Etiket başına örnek sayısı listesi, örnek klasörünü tek tıkla açma
- ⚡ Açılışta kayıtlı örnekler varsa model **otomatik eğitiliyor**
- 🛡️ Model dosyası yoksa, kamera açılmıyorsa, resim okunamıyorsa ya da yeterli etiket yoksa açıklayıcı hata mesajı

![Eğitim ekranı](screenshots/egitim.png)

## 🧠 Görüntü işleme hattı

```mermaid
flowchart LR
    A[📷 Kamera / 🖼️ Resim] --> B[BGR → Gri]
    B --> C[Histogram eşitleme]
    C --> D[Haar Cascade<br/>DetectMultiScale]
    D --> E[Yüz bölgesini kes<br/>100×100]
    E --> F[LBPH Predict]
    F --> G{mesafe ≤ 80?}
    G -- Evet --> H[🏷️ Etiket + skor]
    G -- Hayır --> I[❓ Bilinmiyor]
```

**Güven skoru nasıl okunur?** LBPH bir *mesafe* döndürüyor: **küçük sayı = güçlü eşleşme.** 80'in üstündeki sonuçları "Bilinmiyor" sayıyorum.

## 🧑‍🏫 Kendi modelini eğit

1. 📷 **Kamera Başlat**
2. Etiket kutusuna adını yaz (ör. `Nehir`) → farklı açılardan **Yüzü Örnek Olarak Kaydet**'e 10-15 kez bas
3. Aynısını ikinci bir gönüllü için yap (ör. `Gonullu2`). Alternatif: kendi yüzünü **gözlüklü / gözlüksüz** gibi iki ayrı etiketle kaydet.
4. **Modeli Eğit** → kameraya bak 👀

Örnekler `Belgeler/YMH219-FaceData/<etiket>/` altında 100×100 gri PNG olarak saklanıyor.

## 🏗️ Sınıf yapısı

| Sınıf | Görevi |
|---|---|
| `YuzAlgilayici` | `CascadeClassifier`: gri dönüşüm, histogram eşitleme, `DetectMultiScale` |
| `YuzTanima` | Örnek kaydetme, klasörden LBPH eğitimi, etiket ve mesafe tahmini |
| `Form1` | Kamera döngüsü (`Timer`), çizim, eğitim ekranı |

OpenCV'nin kendi yazı fontu Türkçe karakterleri desteklemiyor (`ş` → `?`). Bu yüzden kutuları OpenCV ile, isimleri GDI+ ile çiziyorum.

## 🚀 Çalıştır

```bash
git clone https://github.com/Nehirkktn/YMH219-FaceRecognition.git
```

1. `FaceRecognition/FaceRecognition.csproj` dosyasını **Visual Studio 2022** ile aç. OpenCvSharp paketleri otomatik iner.
2. `F5` ile çalıştır

**Kullanılan paketler:** `OpenCvSharp4.Windows` (OpenCV + contrib/face) · `OpenCvSharp4.Extensions` (Mat → Bitmap) · `haarcascade_frontalface_default.xml` (`Models/` klasöründe)

## ⚠️ Bilinen sınırlamalar

- Haar Cascade öne bakan yüzlerde iyi; profilde ve loş ışıkta zorlanıyor
- LBPH az örnekle çalışan basit bir yöntem, derin öğrenme modelleri kadar isabetli değil
- `OpenCvSharp4.Windows` sadece Windows'ta çalışıyor

## 🤖 Geliştirme notu

Bu projeyi geliştirirken **Claude (yapay zekâ)** ile birlikte çalıştım; commit'lerde ortak yazar olarak görünmesinin sebebi bu.

## 👩‍💻 Geliştirici

**Nehir Kökten** · 250541039 · [@Nehirkktn](https://github.com/Nehirkktn)
Fırat Üniversitesi Teknoloji Fakültesi — Yazılım Mühendisliği
