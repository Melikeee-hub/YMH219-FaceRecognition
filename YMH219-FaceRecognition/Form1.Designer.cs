using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTop;
        private Button btnStartCamera;
        private Button btnStopCamera;
        private Label lblFaceCount;
        private Label lblStatus;
        private PictureBox picCamera;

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
            this.panelTop = new Panel();
            this.btnStartCamera = new Button();
            this.btnStopCamera = new Button();
            this.lblFaceCount = new Label();
            this.lblStatus = new Label();
            this.picCamera = new PictureBox();

            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCamera)).BeginInit();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = Color.FromArgb(230, 224, 248);
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 82;
            this.panelTop.Padding = new Padding(12);

            // btnStartCamera
            this.btnStartCamera.Text = "Kamerayı Başlat";
            this.btnStartCamera.BackColor = Color.FromArgb(37, 99, 235);
            this.btnStartCamera.ForeColor = Color.White;
            this.btnStartCamera.FlatStyle = FlatStyle.Flat;
            this.btnStartCamera.FlatAppearance.BorderSize = 0;
            this.btnStartCamera.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnStartCamera.Location = new Point(14, 14);
            this.btnStartCamera.Size = new Size(140, 32);
            this.btnStartCamera.Cursor = Cursors.Hand;

            // btnStopCamera
            this.btnStopCamera.Text = "Durdur";
            this.btnStopCamera.BackColor = Color.FromArgb(220, 38, 38);
            this.btnStopCamera.ForeColor = Color.White;
            this.btnStopCamera.FlatStyle = FlatStyle.Flat;
            this.btnStopCamera.FlatAppearance.BorderSize = 0;
            this.btnStopCamera.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnStopCamera.Location = new Point(164, 14);
            this.btnStopCamera.Size = new Size(100, 32);
            this.btnStopCamera.Cursor = Cursors.Hand;

            // lblFaceCount
            this.lblFaceCount.Text = "Algılanan Yüz: 0";
            this.lblFaceCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblFaceCount.ForeColor = Color.FromArgb(30, 41, 59);
            this.lblFaceCount.Location = new Point(285, 18);
            this.lblFaceCount.Size = new Size(160, 24);
            this.lblFaceCount.TextAlign = ContentAlignment.MiddleLeft;

            // lblStatus
            this.lblStatus.Text = "Durum: Kamera kapalı";
            this.lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.FromArgb(15, 118, 110);
            this.lblStatus.Location = new Point(14, 50);
            this.lblStatus.Size = new Size(620, 24);
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            this.panelTop.Controls.Add(this.btnStartCamera);
            this.panelTop.Controls.Add(this.btnStopCamera);
            this.panelTop.Controls.Add(this.lblFaceCount);
            this.panelTop.Controls.Add(this.lblStatus);

            // picCamera
            this.picCamera.Dock = DockStyle.Fill;
            this.picCamera.BackColor = Color.FromArgb(20, 24, 33);
            this.picCamera.SizeMode = PictureBoxSizeMode.Zoom;

            // Form1
            this.ClientSize = new Size(660, 480);
            this.Controls.Add(this.picCamera);
            this.Controls.Add(this.panelTop);
            this.Text = "YMH 219 - Yüz Tanıma Uygulaması";
            this.StartPosition = FormStartPosition.CenterScreen;

            this.panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCamera)).EndInit();
            this.ResumeLayout(false);
        }
    }
}