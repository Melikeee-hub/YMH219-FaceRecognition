using System;
using System.Windows.Forms;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        private bool _isCameraRunning = false;

        public Form1()
        {
            InitializeComponent();

            btnStartCamera.Click += btnStartCamera_Click;
            btnStopCamera.Click += btnStopCamera_Click;
            FormClosing += Form1_FormClosing;

            UpdateUiState();
        }

        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            _isCameraRunning = true;
            UpdateUiState();
            lblStatus.Text = "Durum: Kamera başlatılmaya hazır (2. adımda eklenecek)";
        }

        private void btnStopCamera_Click(object sender, EventArgs e)
        {
            _isCameraRunning = false;
            picCamera.Image = null;
            UpdateUiState();
            lblStatus.Text = "Durum: Kamera durduruldu";
        }

        private void UpdateUiState()
        {
            btnStartCamera.Enabled = !_isCameraRunning;
            btnStopCamera.Enabled = _isCameraRunning;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _isCameraRunning = false;
        }
    }
}