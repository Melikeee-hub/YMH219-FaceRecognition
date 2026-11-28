using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Panel pnlInfo;
        private PictureBox picCamera;

        private Button btnStartCamera;
        private Button btnStopCamera;
        private Button btnSelectImage;
        private Label lblLabelCaption;
        private TextBox txtLabel;
        private Button btnSaveSample;

        private Label lblStatus;
        private Label lblFaceCount;
        private Label lblRecognition;
        private Label lblConfidenceValue;
        private Label lblSamplesCount;

        private Panel cardFaceCount;
        private Label lblCardFaceTitle;

        private Panel cardPrediction;
        private Label lblCardPredTitle;

        private Panel cardConfidence;
        private Label lblCardConfTitle;
        private ProgressBar pbConfidence;
        private Label lblConfNote;

        private Panel cardSamples;
        private Label lblCardSamplesTitle;
        private ListBox lstSamples;
        private Button btnClearSamples;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new Panel();
            this.pnlInfo = new Panel();
            this.picCamera = new PictureBox();

            this.btnStartCamera = new Button();
            this.btnStopCamera = new Button();
            this.btnSelectImage = new Button();
            this.lblLabelCaption = new Label();
            this.txtLabel = new TextBox();
            this.btnSaveSample = new Button();

            this.lblStatus = new Label();
            this.lblFaceCount = new Label();
            this.lblRecognition = new Label();
            this.lblConfidenceValue = new Label();
            this.lblSamplesCount = new Label();

            this.cardFaceCount = new Panel();
            this.lblCardFaceTitle = new Label();

            this.cardPrediction = new Panel();
            this.lblCardPredTitle = new Label();

            this.cardConfidence = new Panel();
            this.lblCardConfTitle = new Label();
            this.pbConfidence = new ProgressBar();
            this.lblConfNote = new Label();

            this.cardSamples = new Panel();
            this.lblCardSamplesTitle = new Label();
            this.lstSamples = new ListBox();
            this.btnClearSamples = new Button();

            this.pnlTop.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCamera)).BeginInit();
            this.cardFaceCount.SuspendLayout();
            this.cardPrediction.SuspendLayout();
            this.cardConfidence.SuspendLayout();
            this.cardSamples.SuspendLayout();
            this.SuspendLayout();

            // Form1
            this.ClientSize = new Size(1100, 680);
            this.MinimumSize = new Size(960, 580);
            this.Text = "YMH 219 - Yüz Algılama ve Tanıma";
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);

            // pnlTop
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 92;
            this.pnlTop.BackColor = Color.White;
            this.pnlTop.Padding = new Padding(12, 8, 12, 8);

            this.btnStartCamera.Text = "Kamerayı Başlat";
            this.btnStartCamera.Location = new Point(12, 12);
            this.btnStartCamera.Size = new Size(125, 34);
            this.btnStartCamera.BackColor = Color.FromArgb(37, 99, 235);
            this.btnStartCamera.ForeColor = Color.White;
            this.btnStartCamera.FlatStyle = FlatStyle.Flat;
            this.btnStartCamera.Click += new EventHandler(this.btnStartCamera_Click);

            this.btnStopCamera.Text = "Durdur";
            this.btnStopCamera.Location = new Point(145, 12);
            this.btnStopCamera.Size = new Size(85, 34);
            this.btnStopCamera.BackColor = Color.FromArgb(220, 38, 38);
            this.btnStopCamera.ForeColor = Color.White;
            this.btnStopCamera.FlatStyle = FlatStyle.Flat;
            this.btnStopCamera.Click += new EventHandler(this.btnStopCamera_Click);

            this.btnSelectImage.Text = "Görüntü Seç";
            this.btnSelectImage.Location = new Point(238, 12);
            this.btnSelectImage.Size = new Size(115, 34);
            this.btnSelectImage.BackColor = Color.FromArgb(79, 70, 229);
            this.btnSelectImage.ForeColor = Color.White;
            this.btnSelectImage.FlatStyle = FlatStyle.Flat;
            this.btnSelectImage.Click += new EventHandler(this.btnSelectImage_Click);

            this.lblLabelCaption.Text = "Etiket:";
            this.lblLabelCaption.Location = new Point(372, 19);
            this.lblLabelCaption.AutoSize = true;
            this.lblLabelCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            this.txtLabel.Location = new Point(425, 16);
            this.txtLabel.Size = new Size(155, 26);
            this.txtLabel.Font = new Font("Segoe UI", 9.5F);
            this.txtLabel.Text = "Ornek_1";

            this.btnSaveSample.Text = "Örnek Kaydet";
            this.btnSaveSample.Location = new Point(590, 12);
            this.btnSaveSample.Size = new Size(120, 34);
            this.btnSaveSample.BackColor = Color.FromArgb(22, 163, 74);
            this.btnSaveSample.ForeColor = Color.White;
            this.btnSaveSample.FlatStyle = FlatStyle.Flat;
            this.btnSaveSample.Click += new EventHandler(this.btnSaveSample_Click);

            this.lblStatus.Text = "Durum: Hazır.";
            this.lblStatus.Location = new Point(14, 56);
            this.lblStatus.Size = new Size(1060, 24);
            this.lblStatus.Font = new Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = Color.FromArgb(51, 65, 85);

            this.pnlTop.Controls.Add(this.btnStartCamera);
            this.pnlTop.Controls.Add(this.btnStopCamera);
            this.pnlTop.Controls.Add(this.btnSelectImage);
            this.pnlTop.Controls.Add(this.lblLabelCaption);
            this.pnlTop.Controls.Add(this.txtLabel);
            this.pnlTop.Controls.Add(this.btnSaveSample);
            this.pnlTop.Controls.Add(this.lblStatus);

            // pnlInfo (Sağ taraftaki düzenli bilgi kutuları)
            this.pnlInfo.Dock = DockStyle.Right;
            this.pnlInfo.Width = 295;
            this.pnlInfo.BackColor = Color.FromArgb(226, 232, 240);
            this.pnlInfo.Padding = new Padding(12);

            // Kutu 1: Algılanan Yüz
            this.cardFaceCount.Location = new Point(12, 12);
            this.cardFaceCount.Size = new Size(270, 78);
            this.cardFaceCount.BackColor = Color.White;

            this.lblCardFaceTitle.Text = "ALGILANAN YÜZ";
            this.lblCardFaceTitle.Location = new Point(12, 8);
            this.lblCardFaceTitle.Size = new Size(245, 18);
            this.lblCardFaceTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblCardFaceTitle.ForeColor = Color.FromArgb(100, 116, 139);

            this.lblFaceCount.Text = "0";
            this.lblFaceCount.Location = new Point(12, 30);
            this.lblFaceCount.Size = new Size(245, 36);
            this.lblFaceCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblFaceCount.ForeColor = Color.FromArgb(15, 23, 42);

            this.cardFaceCount.Controls.Add(this.lblCardFaceTitle);
            this.cardFaceCount.Controls.Add(this.lblFaceCount);

            // Kutu 2: Tahmin Edilen Etiket
            this.cardPrediction.Location = new Point(12, 98);
            this.cardPrediction.Size = new Size(270, 82);
            this.cardPrediction.BackColor = Color.White;

            this.lblCardPredTitle.Text = "TAHMİN EDİLEN ETİKET";
            this.lblCardPredTitle.Location = new Point(12, 8);
            this.lblCardPredTitle.Size = new Size(245, 18);
            this.lblCardPredTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblCardPredTitle.ForeColor = Color.FromArgb(100, 116, 139);

            this.lblRecognition.Text = "Henüz yok";
            this.lblRecognition.Location = new Point(12, 32);
            this.lblRecognition.Size = new Size(246, 38);
            this.lblRecognition.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblRecognition.ForeColor = Color.FromArgb(30, 64, 175);

            this.cardPrediction.Controls.Add(this.lblCardPredTitle);
            this.cardPrediction.Controls.Add(this.lblRecognition);

            // Kutu 3: Benzerlik / Güven Oranı
            this.cardConfidence.Location = new Point(12, 188);
            this.cardConfidence.Size = new Size(270, 106);
            this.cardConfidence.BackColor = Color.White;

            this.lblCardConfTitle.Text = "BENZERLİK / GÜVEN ORANI";
            this.lblCardConfTitle.Location = new Point(12, 8);
            this.lblCardConfTitle.Size = new Size(175, 18);
            this.lblCardConfTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblCardConfTitle.ForeColor = Color.FromArgb(100, 116, 139);

            this.lblConfidenceValue.Text = "0,0%";
            this.lblConfidenceValue.Location = new Point(188, 6);
            this.lblConfidenceValue.Size = new Size(70, 22);
            this.lblConfidenceValue.TextAlign = ContentAlignment.TopRight;
            this.lblConfidenceValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblConfidenceValue.ForeColor = Color.FromArgb(15, 23, 42);

            this.pbConfidence.Location = new Point(12, 36);
            this.pbConfidence.Size = new Size(246, 22);
            this.pbConfidence.Minimum = 0;
            this.pbConfidence.Maximum = 100;
            this.pbConfidence.Value = 0;

            this.lblConfNote.Text = "Şablon benzerlik puanı (0 - 100%)";
            this.lblConfNote.Location = new Point(12, 66);
            this.lblConfNote.Size = new Size(246, 22);
            this.lblConfNote.Font = new Font("Segoe UI", 8.5F);
            this.lblConfNote.ForeColor = Color.FromArgb(71, 85, 105);

            this.cardConfidence.Controls.Add(this.lblCardConfTitle);
            this.cardConfidence.Controls.Add(this.lblConfidenceValue);
            this.cardConfidence.Controls.Add(this.pbConfidence);
            this.cardConfidence.Controls.Add(this.lblConfNote);

            // Kutu 4: Kayıtlı Veritabanı ve Örnek Listesi
            this.cardSamples.Location = new Point(12, 302);
            this.cardSamples.Size = new Size(270, 250);
            this.cardSamples.BackColor = Color.White;

            this.lblCardSamplesTitle.Text = "KAYITLI VERİTABANI (YEREL)";
            this.lblCardSamplesTitle.Location = new Point(12, 8);
            this.lblCardSamplesTitle.Size = new Size(246, 18);
            this.lblCardSamplesTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblCardSamplesTitle.ForeColor = Color.FromArgb(100, 116, 139);

            this.lblSamplesCount.Text = "0 örnek | 0 etiket";
            this.lblSamplesCount.Location = new Point(12, 28);
            this.lblSamplesCount.Size = new Size(246, 24);
            this.lblSamplesCount.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblSamplesCount.ForeColor = Color.FromArgb(22, 101, 52);

            this.lstSamples.Location = new Point(12, 56);
            this.lstSamples.Size = new Size(246, 144);
            this.lstSamples.Font = new Font("Segoe UI", 9F);

            this.btnClearSamples.Text = "Kayıtları Temizle";
            this.btnClearSamples.Location = new Point(12, 208);
            this.btnClearSamples.Size = new Size(246, 30);
            this.btnClearSamples.BackColor = Color.FromArgb(241, 245, 249);
            this.btnClearSamples.ForeColor = Color.FromArgb(153, 27, 27);
            this.btnClearSamples.FlatStyle = FlatStyle.Flat;
            this.btnClearSamples.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnClearSamples.Click += new EventHandler(this.btnClearSamples_Click);

            this.cardSamples.Controls.Add(this.lblCardSamplesTitle);
            this.cardSamples.Controls.Add(this.lblSamplesCount);
            this.cardSamples.Controls.Add(this.lstSamples);
            this.cardSamples.Controls.Add(this.btnClearSamples);

            this.pnlInfo.Controls.Add(this.cardFaceCount);
            this.pnlInfo.Controls.Add(this.cardPrediction);
            this.pnlInfo.Controls.Add(this.cardConfidence);
            this.pnlInfo.Controls.Add(this.cardSamples);

            // picCamera
            this.picCamera.Dock = DockStyle.Fill;
            this.picCamera.BackColor = Color.FromArgb(15, 23, 42);
            this.picCamera.SizeMode = PictureBoxSizeMode.Zoom;

            this.Controls.Add(this.picCamera);
            this.Controls.Add(this.pnlInfo);
            this.Controls.Add(this.pnlTop);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCamera)).EndInit();
            this.cardFaceCount.ResumeLayout(false);
            this.cardPrediction.ResumeLayout(false);
            this.cardConfidence.ResumeLayout(false);
            this.cardSamples.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}