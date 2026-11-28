using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        private VideoCapture _capture;
        private CascadeClassifier _faceCascade;
        private CancellationTokenSource _cts;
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
            string cascadePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haarcascade_frontalface_default.xml");
            if (!File.Exists(cascadePath))
            {
                MessageBox.Show(
                    "haarcascade_frontalface_default.xml dosyası bulunamadı. Dosyayı proje klasörüne ekleyip 'Çıktı Dizinine Kopyala' ayarını 'Her zaman kopyala' yapın.",
                    "Eksik Dosya",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _faceCascade = new CascadeClassifier(cascadePath);
                if (_faceCascade.Empty())
                {
                    MessageBox.Show("Yüz algılama modeli yüklenemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    CleanupCamera();
                    return;
                }

                _capture = new VideoCapture(0);
                if (!_capture.IsOpened())
                {
                    MessageBox.Show("Kamera açılamadı. Başka bir uygulamanın kamerayı kullanmadığından emin olun.", "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    CleanupCamera();
                    return;
                }

                _isCameraRunning = true;
                _cts = new CancellationTokenSource();
                UpdateUiState();
                lblStatus.Text = "Durum: Kamera çalışıyor ve yüz aranıyor...";

                _ = CameraLoopAsync(_cts.Token);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kamera başlatılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CleanupCamera();
                _isCameraRunning = false;
                UpdateUiState();
                lblStatus.Text = "Durum: Kamera kapalı";
            }
        }

        private void btnStopCamera_Click(object sender, EventArgs e)
        {
            StopCamera();
        }

        private void StopCamera()
        {
            _isCameraRunning = false;
            CleanupCamera();

            SafeInvoke(() =>
            {
                if (picCamera.Image != null)
                {
                    Image oldImage = picCamera.Image;
                    picCamera.Image = null;
                    oldImage.Dispose();
                }

                lblFaceCount.Text = "Algılanan Yüz: 0";
                lblStatus.Text = "Durum: Kamera durduruldu";
                UpdateUiState();
            });
        }

        private async Task CameraLoopAsync(CancellationToken token)
        {
            using (Mat frame = new Mat())
            using (Mat gray = new Mat())
            {
                while (!token.IsCancellationRequested && _capture != null && _capture.IsOpened())
                {
                    try
                    {
                        if (!_capture.Read(frame) || frame.Empty())
                        {
                            await Task.Delay(30, token);
                            continue;
                        }

                        Cv2.Flip(frame, frame, FlipMode.Y);
                        Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
                        Cv2.EqualizeHist(gray, gray);

                        OpenCvSharp.Rect[] faces = _faceCascade.DetectMultiScale(
                            gray,
                            scaleFactor: 1.1,
                            minNeighbors: 5,
                            flags: HaarDetectionTypes.ScaleImage,
                            minSize: new OpenCvSharp.Size(60, 60));

                        foreach (OpenCvSharp.Rect face in faces)
                        {
                            Cv2.Rectangle(frame, face, Scalar.LimeGreen, 2);
                        }

                        Bitmap bitmap = BitmapConverter.ToBitmap(frame);
                        int faceCount = faces.Length;

                        SafeInvoke(() =>
                        {
                            if (token.IsCancellationRequested || IsDisposed)
                            {
                                bitmap.Dispose();
                                return;
                            }

                            Image previous = picCamera.Image;
                            picCamera.Image = bitmap;
                            previous?.Dispose();

                            lblFaceCount.Text = $"Algılanan Yüz: {faceCount}";
                            lblStatus.Text = faceCount > 0
                                ? $"Durum: {faceCount} yüz algılandı"
                                : "Durum: Kamera çalışıyor (Yüz bekleniyor)";
                        });

                        await Task.Delay(30, token);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch
                    {
                        break;
                    }
                }
            }
        }

        private void CleanupCamera()
        {
            try { _cts?.Cancel(); } catch { }
            try { _cts?.Dispose(); } catch { }
            _cts = null;

            try { _capture?.Release(); } catch { }
            try { _capture?.Dispose(); } catch { }
            _capture = null;

            try { _faceCascade?.Dispose(); } catch { }
            _faceCascade = null;
        }

        private void UpdateUiState()
        {
            btnStartCamera.Enabled = !_isCameraRunning;
            btnStopCamera.Enabled = _isCameraRunning;
        }

        private void SafeInvoke(Action action)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCamera();
        }
    }
}