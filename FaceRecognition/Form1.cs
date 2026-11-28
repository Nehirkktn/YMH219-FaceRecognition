using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private YuzAlgilayici algilayici;
        private YuzTanima tanima;
        private VideoCapture kamera;

        // Son işlenen karenin gri hali ve bulunan yüzler ("örnek kaydet" için)
        private Mat sonGri;
        private Rect[] sonYuzler = new Rect[0];

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                string modelYolu = Path.Combine(AppContext.BaseDirectory, "Models", "haarcascade_frontalface_default.xml");
                algilayici = new YuzAlgilayici(modelYolu);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnKameraBaslat.Enabled = false;
                btnGoruntuSec.Enabled = false;
            }

            // Örnekler Belgeler klasöründe tutulur, program yeniden derlense de silinmez
            string veriKlasoru = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "YMH219-FaceData");
            tanima = new YuzTanima(veriKlasoru);

            OrnekleriGoster();
            // Daha önce örnek kaydedildiyse açılışta otomatik eğit
            try
            {
                tanima.Egit();
                DurumYaz("Model eğitildi.");
            }
            catch (Exception)
            {
                DurumYaz("Model henüz eğitilmedi: en az 2 etiket için örnek kaydedin.");
            }
            ButonlariGuncelle();
        }

        // ---------- Kamera ----------

        private void btnKameraBaslat_Click(object sender, EventArgs e)
        {
            kamera = new VideoCapture(0);
            if (!kamera.IsOpened())
            {
                kamera.Dispose();
                kamera = null;
                MessageBox.Show("Kamera açılamadı. Kameranın bağlı olduğunu ve başka bir uygulamanın kullanmadığını kontrol edin.",
                    "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            kameraTimer.Start();
            DurumYaz("Kamera açık.");
            ButonlariGuncelle();
        }

        private void btnKameraDurdur_Click(object sender, EventArgs e)
        {
            KamerayiKapat();
            DurumYaz("Kamera durduruldu.");
        }

        private void KamerayiKapat()
        {
            kameraTimer.Stop();
            kamera?.Release();
            kamera?.Dispose();
            kamera = null;
            ButonlariGuncelle();
        }

        // Her tick'te kameradan bir kare okunur ve işlenir
        private void kameraTimer_Tick(object sender, EventArgs e)
        {
            using (Mat kare = new Mat())
            {
                if (!kamera.Read(kare) || kare.Empty())
                {
                    return;
                }
                KareyiIsle(kare);
            }
        }

        // ---------- Dosyadan görüntü ----------

        private void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                KamerayiKapat();
                using (Mat resim = Cv2.ImRead(dialog.FileName))
                {
                    if (resim.Empty())
                    {
                        MessageBox.Show("Resim okunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    KareyiIsle(resim);
                    DurumYaz("Görüntü: " + Path.GetFileName(dialog.FileName));
                }
            }
        }

        // ---------- Algılama + tanıma + çizim ----------

        private void KareyiIsle(Mat kare)
        {
            sonGri?.Dispose();
            sonYuzler = algilayici.Algila(kare, out sonGri);

            // Etiketleri hesapla
            string[] etiketler = new string[sonYuzler.Length];
            for (int i = 0; i < sonYuzler.Length; i++)
            {
                Cv2.Rectangle(kare, sonYuzler[i], Scalar.LimeGreen, 2);

                if (tanima.Egitildi)
                {
                    string ad = tanima.Tahmin(sonGri, sonYuzler[i], out double mesafe);
                    etiketler[i] = ad + "  (" + mesafe.ToString("0.0") + ")";
                }
                else
                {
                    etiketler[i] = "Yüz";
                }
            }

            // OpenCV'nin yazı fontu Türkçe karakter desteklemediği için yazıları GDI+ ile çiz
            Bitmap bitmap = kare.ToBitmap();
            using (Graphics g = Graphics.FromImage(bitmap))
            using (Font font = new Font("Segoe UI", 14, FontStyle.Bold))
            {
                for (int i = 0; i < sonYuzler.Length; i++)
                {
                    g.DrawString(etiketler[i], font, Brushes.LimeGreen, sonYuzler[i].X, Math.Max(0, sonYuzler[i].Y - 28));
                }
            }

            Image eski = picGoruntu.Image;
            picGoruntu.Image = bitmap;
            eski?.Dispose();   // bellek sızıntısını önle

            lblSonuc.Text = sonYuzler.Length == 0
                ? "Yüz bulunamadı"
                : "Algılanan: " + string.Join(", ", etiketler);
            btnOrnekKaydet.Enabled = sonYuzler.Length == 1;
        }

        // ---------- Eğitim ----------

        private void btnOrnekKaydet_Click(object sender, EventArgs e)
        {
            string etiket = txtEtiket.Text.Trim();
            if (etiket == "" || etiket.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show("Geçerli bir etiket (kişi adı) girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (sonGri == null || sonYuzler.Length != 1)
            {
                MessageBox.Show("Örnek kaydetmek için görüntüde tam olarak 1 yüz olmalı.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                tanima.OrnekKaydet(sonGri, sonYuzler[0], etiket);
                OrnekleriGoster();
                DurumYaz("\"" + etiket + "\" için örnek kaydedildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Örnek kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEgit_Click(object sender, EventArgs e)
        {
            try
            {
                tanima.Egit();
                DurumYaz("Model eğitildi.");
                MessageBox.Show("Model eğitildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKlasorAc_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("explorer.exe", tanima.VeriKlasoru);
        }

        // ---------- Yardımcılar ----------

        private void OrnekleriGoster()
        {
            lstOrnekler.Items.Clear();
            foreach (KeyValuePair<string, int> cift in tanima.OrnekSayilari())
            {
                lstOrnekler.Items.Add(cift.Key + " : " + cift.Value + " örnek");
            }
        }

        private void ButonlariGuncelle()
        {
            bool kameraAcik = kamera != null;
            btnKameraBaslat.Enabled = algilayici != null && !kameraAcik;
            btnKameraDurdur.Enabled = kameraAcik;
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = mesaj;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            KamerayiKapat();
            sonGri?.Dispose();
            algilayici?.Dispose();
            tanima?.Dispose();
        }
    }
}
