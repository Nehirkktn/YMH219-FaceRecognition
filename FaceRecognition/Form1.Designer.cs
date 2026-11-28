namespace FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            kameraTimer = new System.Windows.Forms.Timer(components);
            picGoruntu = new PictureBox();
            btnKameraBaslat = new Button();
            btnKameraDurdur = new Button();
            btnGoruntuSec = new Button();
            lblSonuc = new Label();
            grpEgitim = new GroupBox();
            lblEtiket = new Label();
            txtEtiket = new TextBox();
            btnOrnekKaydet = new Button();
            lstOrnekler = new ListBox();
            btnEgit = new Button();
            btnKlasorAc = new Button();
            lblDurum = new Label();
            ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
            grpEgitim.SuspendLayout();
            SuspendLayout();
            //
            // kameraTimer
            //
            kameraTimer.Interval = 40;
            kameraTimer.Tick += kameraTimer_Tick;
            //
            // picGoruntu
            //
            picGoruntu.BackColor = Color.Black;
            picGoruntu.Location = new Point(12, 54);
            picGoruntu.Name = "picGoruntu";
            picGoruntu.Size = new Size(640, 480);
            picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            picGoruntu.TabIndex = 0;
            picGoruntu.TabStop = false;
            //
            // btnKameraBaslat
            //
            btnKameraBaslat.Location = new Point(12, 12);
            btnKameraBaslat.Name = "btnKameraBaslat";
            btnKameraBaslat.Size = new Size(120, 32);
            btnKameraBaslat.TabIndex = 1;
            btnKameraBaslat.Text = "Kamera Başlat";
            btnKameraBaslat.UseVisualStyleBackColor = true;
            btnKameraBaslat.Click += btnKameraBaslat_Click;
            //
            // btnKameraDurdur
            //
            btnKameraDurdur.Location = new Point(138, 12);
            btnKameraDurdur.Name = "btnKameraDurdur";
            btnKameraDurdur.Size = new Size(120, 32);
            btnKameraDurdur.TabIndex = 2;
            btnKameraDurdur.Text = "Kamera Durdur";
            btnKameraDurdur.UseVisualStyleBackColor = true;
            btnKameraDurdur.Click += btnKameraDurdur_Click;
            //
            // btnGoruntuSec
            //
            btnGoruntuSec.Location = new Point(264, 12);
            btnGoruntuSec.Name = "btnGoruntuSec";
            btnGoruntuSec.Size = new Size(120, 32);
            btnGoruntuSec.TabIndex = 3;
            btnGoruntuSec.Text = "Görüntü Seç";
            btnGoruntuSec.UseVisualStyleBackColor = true;
            btnGoruntuSec.Click += btnGoruntuSec_Click;
            //
            // lblSonuc
            //
            lblSonuc.AutoSize = true;
            lblSonuc.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSonuc.Location = new Point(12, 542);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(120, 20);
            lblSonuc.TabIndex = 4;
            lblSonuc.Text = "Algılanan: -";
            //
            // grpEgitim
            //
            grpEgitim.Controls.Add(lblEtiket);
            grpEgitim.Controls.Add(txtEtiket);
            grpEgitim.Controls.Add(btnOrnekKaydet);
            grpEgitim.Controls.Add(lstOrnekler);
            grpEgitim.Controls.Add(btnEgit);
            grpEgitim.Controls.Add(btnKlasorAc);
            grpEgitim.Location = new Point(664, 54);
            grpEgitim.Name = "grpEgitim";
            grpEgitim.Size = new Size(240, 480);
            grpEgitim.TabIndex = 5;
            grpEgitim.TabStop = false;
            grpEgitim.Text = "Eğitim (Yerel Örnekler)";
            //
            // lblEtiket
            //
            lblEtiket.AutoSize = true;
            lblEtiket.Location = new Point(12, 26);
            lblEtiket.Name = "lblEtiket";
            lblEtiket.Size = new Size(110, 15);
            lblEtiket.TabIndex = 0;
            lblEtiket.Text = "Etiket (kişi adı):";
            //
            // txtEtiket
            //
            txtEtiket.Location = new Point(12, 46);
            txtEtiket.Name = "txtEtiket";
            txtEtiket.Size = new Size(216, 23);
            txtEtiket.TabIndex = 1;
            //
            // btnOrnekKaydet
            //
            btnOrnekKaydet.Enabled = false;
            btnOrnekKaydet.Location = new Point(12, 78);
            btnOrnekKaydet.Name = "btnOrnekKaydet";
            btnOrnekKaydet.Size = new Size(216, 32);
            btnOrnekKaydet.TabIndex = 2;
            btnOrnekKaydet.Text = "Yüzü Örnek Olarak Kaydet";
            btnOrnekKaydet.UseVisualStyleBackColor = true;
            btnOrnekKaydet.Click += btnOrnekKaydet_Click;
            //
            // lstOrnekler
            //
            lstOrnekler.FormattingEnabled = true;
            lstOrnekler.ItemHeight = 15;
            lstOrnekler.Location = new Point(12, 122);
            lstOrnekler.Name = "lstOrnekler";
            lstOrnekler.Size = new Size(216, 244);
            lstOrnekler.TabIndex = 3;
            //
            // btnEgit
            //
            btnEgit.Location = new Point(12, 378);
            btnEgit.Name = "btnEgit";
            btnEgit.Size = new Size(216, 36);
            btnEgit.TabIndex = 4;
            btnEgit.Text = "Modeli Eğit";
            btnEgit.UseVisualStyleBackColor = true;
            btnEgit.Click += btnEgit_Click;
            //
            // btnKlasorAc
            //
            btnKlasorAc.Location = new Point(12, 424);
            btnKlasorAc.Name = "btnKlasorAc";
            btnKlasorAc.Size = new Size(216, 32);
            btnKlasorAc.TabIndex = 5;
            btnKlasorAc.Text = "Örnek Klasörünü Aç";
            btnKlasorAc.UseVisualStyleBackColor = true;
            btnKlasorAc.Click += btnKlasorAc_Click;
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.ForeColor = Color.DimGray;
            lblDurum.Location = new Point(400, 21);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(40, 15);
            lblDurum.TabIndex = 6;
            lblDurum.Text = "Hazır.";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(916, 574);
            Controls.Add(lblDurum);
            Controls.Add(grpEgitim);
            Controls.Add(lblSonuc);
            Controls.Add(btnGoruntuSec);
            Controls.Add(btnKameraDurdur);
            Controls.Add(btnKameraBaslat);
            Controls.Add(picGoruntu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yüz Algılama ve Tanıma (OpenCV)";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
            grpEgitim.ResumeLayout(false);
            grpEgitim.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer kameraTimer;
        private PictureBox picGoruntu;
        private Button btnKameraBaslat;
        private Button btnKameraDurdur;
        private Button btnGoruntuSec;
        private Label lblSonuc;
        private GroupBox grpEgitim;
        private Label lblEtiket;
        private TextBox txtEtiket;
        private Button btnOrnekKaydet;
        private ListBox lstOrnekler;
        private Button btnEgit;
        private Button btnKlasorAc;
        private Label lblDurum;
    }
}
