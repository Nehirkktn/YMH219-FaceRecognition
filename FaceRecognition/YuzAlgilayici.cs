using OpenCvSharp;

namespace FaceRecognition
{
    // Haar Cascade ile görüntüdeki yüz bölgelerini bulur
    public class YuzAlgilayici : IDisposable
    {
        private readonly CascadeClassifier siniflandirici;

        public YuzAlgilayici(string modelYolu)
        {
            if (!File.Exists(modelYolu))
            {
                throw new FileNotFoundException("Yüz algılama modeli bulunamadı.", modelYolu);
            }

            siniflandirici = new CascadeClassifier(modelYolu);
            if (siniflandirici.Empty())
            {
                throw new InvalidOperationException("Yüz algılama modeli yüklenemedi: " + modelYolu);
            }
        }

        // Renkli görüntüyü griye çevirip yüz dikdörtgenlerini döndürür
        public Rect[] Algila(Mat renkliGoruntu, out Mat gri)
        {
            gri = new Mat();
            Cv2.CvtColor(renkliGoruntu, gri, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gri, gri);   // ışık farklarını azaltır

            return siniflandirici.DetectMultiScale(
                gri,
                scaleFactor: 1.1,
                minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new OpenCvSharp.Size(80, 80));
        }

        public void Dispose()
        {
            siniflandirici.Dispose();
        }
    }
}
