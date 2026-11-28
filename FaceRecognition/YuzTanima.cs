using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition
{
    // Yerel örnek klasöründen LBPH modeli eğitir ve yüzleri etiketler.
    // Klasör yapısı:  veriKlasoru/<etiket>/<resim>.png
    public class YuzTanima : IDisposable
    {
        public const int YuzBoyutu = 100;          // tüm yüz örnekleri 100x100 gri
        public const double BilinmiyorEsigi = 80;   // LBPH mesafesi bunun üstündeyse "Bilinmiyor"

        private readonly string veriKlasoru;
        private LBPHFaceRecognizer model;
        private readonly Dictionary<int, string> etiketAdlari = new Dictionary<int, string>();

        public bool Egitildi { get; private set; }

        public YuzTanima(string veriKlasoru)
        {
            this.veriKlasoru = veriKlasoru;
            Directory.CreateDirectory(veriKlasoru);
        }

        public string VeriKlasoru
        {
            get { return veriKlasoru; }
        }

        // Gri görüntüden yüz bölgesini kesip örnek olarak kaydeder
        public void OrnekKaydet(Mat gri, Rect yuz, string etiket)
        {
            string klasor = Path.Combine(veriKlasoru, etiket);
            Directory.CreateDirectory(klasor);

            using (Mat kesit = YuzuHazirla(gri, yuz))
            {
                string dosya = Path.Combine(klasor, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");
                Cv2.ImWrite(dosya, kesit);
            }
        }

        // Etiket adı → örnek sayısı
        public Dictionary<string, int> OrnekSayilari()
        {
            Dictionary<string, int> sayilar = new Dictionary<string, int>();
            foreach (string klasor in Directory.GetDirectories(veriKlasoru))
            {
                sayilar[Path.GetFileName(klasor)] = Directory.GetFiles(klasor, "*.png").Length;
            }
            return sayilar;
        }

        // En az iki farklı etiket gerekir; yoksa hata fırlatır
        public void Egit()
        {
            List<Mat> resimler = new List<Mat>();
            List<int> etiketler = new List<int>();
            etiketAdlari.Clear();

            int etiketNo = 0;
            foreach (string klasor in Directory.GetDirectories(veriKlasoru))
            {
                string[] dosyalar = Directory.GetFiles(klasor, "*.png");
                if (dosyalar.Length == 0)
                {
                    continue;
                }

                etiketAdlari[etiketNo] = Path.GetFileName(klasor);
                foreach (string dosya in dosyalar)
                {
                    Mat resim = Cv2.ImRead(dosya, ImreadModes.Grayscale);
                    if (!resim.Empty())
                    {
                        resimler.Add(resim);
                        etiketler.Add(etiketNo);
                    }
                }
                etiketNo++;
            }

            try
            {
                if (etiketAdlari.Count < 2)
                {
                    throw new InvalidOperationException(
                        "Eğitim için en az 2 farklı etiketten örnek gerekir. Şu an: " + etiketAdlari.Count);
                }

                model?.Dispose();
                model = LBPHFaceRecognizer.Create();
                model.Train(resimler, etiketler);
                Egitildi = true;
            }
            finally
            {
                foreach (Mat resim in resimler)
                {
                    resim.Dispose();
                }
            }
        }

        // Etiket adı ve güven (LBPH mesafesi: küçük = daha emin) döndürür
        public string Tahmin(Mat gri, Rect yuz, out double mesafe)
        {
            mesafe = 0;
            if (!Egitildi)
            {
                return "?";
            }

            using (Mat kesit = YuzuHazirla(gri, yuz))
            {
                model.Predict(kesit, out int etiket, out mesafe);
                if (mesafe > BilinmiyorEsigi || !etiketAdlari.ContainsKey(etiket))
                {
                    return "Bilinmiyor";
                }
                return etiketAdlari[etiket];
            }
        }

        private static Mat YuzuHazirla(Mat gri, Rect yuz)
        {
            Mat kesit = new Mat();
            using (Mat bolge = new Mat(gri, yuz))
            {
                Cv2.Resize(bolge, kesit, new OpenCvSharp.Size(YuzBoyutu, YuzBoyutu));
            }
            return kesit;
        }

        public void Dispose()
        {
            model?.Dispose();
        }
    }
}
