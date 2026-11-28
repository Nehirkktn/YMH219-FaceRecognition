# YMH219-FaceRecognition — OpenCV ile Yüz Algılama ve Tanıma

Kameradan ya da seçilen bir resimden alınan görüntüde yüzleri Haar Cascade ile algılayan, kullanıcının oluşturduğu küçük yerel örnek kümesiyle LBPH modelini eğitip yüzleri etiketleyen Windows Forms uygulaması.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak hazırlanmıştır.

> **Kapsam:** Uygulama yalnızca ders kapsamında, yerel ve gönüllü örneklerle kullanılmak içindir. Örnekler sadece bilgisayarda saklanır, hiçbir yere gönderilmez.

## Kullanılan Teknolojiler

- C# / .NET 8 (`net8.0-windows`), Windows Forms
- NuGet:
  - **OpenCvSharp4.Windows 4.10.0.20241108**: OpenCV + opencv_contrib (`face` modülü)
  - **OpenCvSharp4.Extensions 4.10.0.20241108**: `Mat` → `Bitmap` dönüşümü
- `haarcascade_frontalface_default.xml`: OpenCV'nin hazır yüz algılama modeli (`Models/` klasöründe)
- `LBPHFaceRecognizer`: yüz tanıma modeli

## Kurulum ve Çalıştırma

1. `git clone https://github.com/Nehirkktn/YMH219-FaceRecognition.git`
2. `FaceRecognition/FaceRecognition.csproj` dosyasını Visual Studio 2022 ile açın. NuGet paketleri derlemede otomatik iner.
3. `F5` ile çalıştırın.

## Kullanım (Tanıma Gösterimi)

1. **Kamera Başlat**'a basın, yüzünüz yeşil dikdörtgenle işaretlenir.
2. Etiket kutusuna kişi adını yazın (ör. `Nehir`). Farklı açılardan **Yüzü Örnek Olarak Kaydet**'e 10-15 kez basın.
3. Aynı işlemi ikinci bir gönüllü için yapın (ör. `Gonullu2`). Ödevin izin verdiği alternatif: kendi yüzünüzün farklı örneklerini (gözlüklü/gözlüksüz gibi) iki ayrı etiket olarak kaydedebilirsiniz.
4. **Modeli Eğit**'e basın. Algılanan yüzün üstünde etiket ve güven skoru görünür.

## Temel Özellikler

- **Kamera Başlat / Durdur** ve **Görüntü Seç** (jpg, png, bmp)
- Algılanan her yüz dikdörtgen ile işaretlenir; birden fazla yüz aynı karede işaretlenebilir
- Tahmin edilen etiket ve **güven skoru** (LBPH mesafesi) görüntü üzerinde ve altta gösterilir. Mesafe ne kadar küçükse eşleşme o kadar güçlüdür; 80'in üstündeki sonuçlar **Bilinmiyor** sayılır
- Basit eğitim ekranı: etiketli örnek kaydetme, etiket başına örnek sayısı listesi, örnek klasörünü açma
- Örnekler `Belgeler/YMH219-FaceData/<etiket>/` altında 100x100 gri PNG olarak saklanır; uygulama açılışta modeli otomatik eğitir
- Hata yönetimi: model dosyası yoksa, kamera açılamıyorsa, resim okunamıyorsa veya eğitim için yeterli etiket yoksa kullanıcıya mesaj gösterilir

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `YuzAlgilayici` | `CascadeClassifier` ile gri dönüşüm, histogram eşitleme, `DetectMultiScale` |
| `YuzTanima` | Örnek kaydetme, klasörden LBPH eğitimi, etiket/mesafe tahmini |
| `Form1` | Kamera döngüsü (`Timer`), çizim, eğitim ekranı |

## Ekran Görüntüleri

![Yüz algılama ve tanıma](screenshots/tanima.png)

![Eğitim ekranı](screenshots/egitim.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Haar Cascade yalnızca öne bakan yüzlerde iyi çalışır; profil ve düşük ışıkta başarı düşer.
- LBPH, az örnekle çalışan basit bir yöntemdir; derin öğrenme tabanlı modeller kadar doğru değildir.
- OpenCvSharp4.Windows paketi yalnızca Windows'ta çalışır.

## Öğrenci

- **Ad Soyad:** Nehir Kökten
- **Öğrenci No:** 250541039
