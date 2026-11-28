using System;
using System.Collections.Generic;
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
        private readonly object _frameLock = new object();
        private readonly SimpleFaceRecognizer _recognizer;
        private CascadeClassifier _faceCascade;

        private VideoCapture _capture;
        private CancellationTokenSource _cameraCts;
        private Task _cameraTask;

        private Mat _currentFrame;
        private Mat _lastDetectedGrayFace;

        public Form1()
        {
            InitializeComponent();

            string appDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "YMH219_FaceRecognition");
            string dbPath = Path.Combine(appDataFolder, "face_samples.bin");

            _recognizer = new SimpleFaceRecognizer(dbPath);
            InitializeCascade();
            UpdateSummaryCards(0, "Henüz yok", 0, _recognizer.SampleCount, _recognizer.LabelCount, _recognizer.GetSampleSummaries());
        }

        private void InitializeCascade()
        {
            string[] candidatePaths =
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haarcascade_frontalface_default.xml"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cascades", "haarcascade_frontalface_default.xml"),
                Path.Combine(Directory.GetCurrentDirectory(), "haarcascade_frontalface_default.xml")
            };

            string cascadePath = null;
            foreach (string path in candidatePaths)
            {
                if (File.Exists(path))
                {
                    cascadePath = path;
                    break;
                }
            }

            if (cascadePath == null)
            {
                lblStatus.Text = "Durum: haarcascade_frontalface_default.xml bulunamadı. Çıktı klasörüne ekleyin.";
                return;
            }

            try
            {
                _faceCascade = new CascadeClassifier(cascadePath);
                if (_faceCascade.Empty())
                {
                    _faceCascade.Dispose();
                    _faceCascade = null;
                    lblStatus.Text = "Durum: Yüz algılama modeli yüklenemedi.";
                }
            }
            catch (Exception ex)
            {
                _faceCascade = null;
                lblStatus.Text = $"Durum: Model hatası - {ex.Message}";
            }
        }

        private async void btnStartCamera_Click(object sender, EventArgs e)
        {
            if (_cameraTask != null && !_cameraTask.IsCompleted)
                return;

            if (_faceCascade == null || _faceCascade.Empty())
            {
                MessageBox.Show(
                    "haarcascade_frontalface_default.xml dosyası bulunamadı. Lütfen dosyayı proje/çıktı klasörüne ekleyin.",
                    "Model Eksik",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                StopCameraLoop();

                _capture = new VideoCapture(0);
                if (!_capture.IsOpened())
                {
                    _capture.Dispose();
                    _capture = null;
                    lblStatus.Text = "Durum: Kamera açılamadı. Görüntü Seç ile fotoğraf yükleyebilirsiniz.";
                    MessageBox.Show(
                        "Kamera cihazına erişilemedi. İsterseniz 'Görüntü Seç' butonuyla fotoğraf üzerinden test yapabilirsiniz.",
                        "Kamera Uyarısı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                _cameraCts = new CancellationTokenSource();
                var token = _cameraCts.Token;
                lblStatus.Text = "Durum: Kamera çalışıyor...";

                _cameraTask = Task.Run(() => CameraLoop(token), token);
                await _cameraTask;
            }
            catch (OperationCanceledException)
            {
                // Normal durdurma akışı
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Durum: Kamera hatası - {ex.Message}";
            }
        }

        private void CameraLoop(CancellationToken token)
        {
            using (var frame = new Mat())
            {
                while (!token.IsCancellationRequested)
                {
                    if (_capture == null || !_capture.IsOpened() || !_capture.Read(frame) || frame.Empty())
                    {
                        Thread.Sleep(30);
                        continue;
                    }

                    ProcessAndDisplayFrame(frame);
                    Thread.Sleep(30);
                }
            }
        }

        private void btnStopCamera_Click(object sender, EventArgs e)
        {
            StopCameraLoop();
            lblStatus.Text = "Durum: Kamera durduruldu.";
        }

        private void StopCameraLoop()
        {
            try
            {
                if (_cameraCts != null)
                {
                    _cameraCts.Cancel();
                }

                if (_cameraTask != null && !_cameraTask.IsCompleted)
                {
                    _cameraTask.Wait(500);
                }
            }
            catch
            {
                // Durdurma sırasında oluşan iptal/bekleme hatalarını yut
            }
            finally
            {
                _cameraCts?.Dispose();
                _cameraCts = null;
                _cameraTask = null;

                if (_capture != null)
                {
                    if (_capture.IsOpened())
                        _capture.Release();
                    _capture.Dispose();
                    _capture = null;
                }
            }
        }

        private void btnSelectImage_Click(object sender, EventArgs e)
        {
            if (_faceCascade == null || _faceCascade.Empty())
            {
                MessageBox.Show(
                    "haarcascade_frontalface_default.xml dosyası bulunamadı. Lütfen dosyayı proje/çıktı klasörüne ekleyin.",
                    "Model Eksik",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Yüz Görüntüsü Seç";
                ofd.Filter = "Görüntü Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                StopCameraLoop();

                try
                {
                    using (var loaded = Cv2.ImRead(ofd.FileName, ImreadModes.Color))
                    {
                        if (loaded.Empty())
                        {
                            MessageBox.Show("Seçilen görüntü okunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        ProcessAndDisplayFrame(loaded);
                        lblStatus.Text = $"Durum: Görüntü yüklendi ({Path.GetFileName(ofd.FileName)}).";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Görüntü işlenirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ProcessAndDisplayFrame(Mat sourceFrame)
        {
            if (sourceFrame == null || sourceFrame.Empty() || _faceCascade == null || _faceCascade.Empty())
                return;

            Mat annotated = sourceFrame.Clone();
            Rect[] faces = Array.Empty<Rect>();
            string topLabel = "Henüz yok";
            double topConfidence = 0.0;
            Mat firstFaceGray = null;

            using (var gray = new Mat())
            {
                Cv2.CvtColor(sourceFrame, gray, ColorConversionCodes.BGR2GRAY);
                Cv2.EqualizeHist(gray, gray);

                faces = _faceCascade.DetectMultiScale(
                    gray,
                    scaleFactor: 1.1,
                    minNeighbors: 5,
                    flags: HaarDetectionTypes.ScaleImage,
                    minSize: new OpenCvSharp.Size(60, 60));

                for (int i = 0; i < faces.Length; i++)
                {
                    var rect = faces[i];
                    Cv2.Rectangle(annotated, rect, Scalar.LimeGreen, 2);

                    using (var faceRoi = new Mat(gray, rect))
                    {
                        if (i == 0)
                        {
                            firstFaceGray = faceRoi.Clone();
                        }

                        var prediction = _recognizer.Predict(faceRoi);
                        string overlayText = prediction.HasMatch
                            ? $"{prediction.Label} ({prediction.ConfidencePercent:0.0}%)"
                            : "Yüz Algılandı";

                        if (i == 0)
                        {
                            topLabel = prediction.Label;
                            topConfidence = prediction.ConfidencePercent;
                        }

                        int textY = Math.Max(22, rect.Y - 8);
                        Cv2.PutText(
                            annotated,
                            overlayText,
                            new OpenCvSharp.Point(rect.X, textY),
                            HersheyFonts.HersheySimplex,
                            0.65,
                            Scalar.LimeGreen,
                            2);
                    }
                }
            }

            lock (_frameLock)
            {
                _currentFrame?.Dispose();
                _currentFrame = annotated.Clone();

                _lastDetectedGrayFace?.Dispose();
                _lastDetectedGrayFace = firstFaceGray;
            }

            Bitmap bitmapToShow = BitmapConverter.ToBitmap(annotated);
            annotated.Dispose();

            UpdatePictureBox(bitmapToShow);
            UpdateSummaryCards(
                faces.Length,
                topLabel,
                topConfidence,
                _recognizer.SampleCount,
                _recognizer.LabelCount,
                _recognizer.GetSampleSummaries());
        }

        private void btnSaveSample_Click(object sender, EventArgs e)
        {
            string label = txtLabel.Text.Trim();
            if (string.IsNullOrWhiteSpace(label))
            {
                MessageBox.Show("Lütfen kaydetmek için bir etiket adı girin.", "Etiket Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLabel.Focus();
                return;
            }

            Mat faceToSave = null;
            Mat frameToReprocess = null;

            lock (_frameLock)
            {
                if (_lastDetectedGrayFace != null && !_lastDetectedGrayFace.Empty())
                {
                    faceToSave = _lastDetectedGrayFace.Clone();
                }

                if (_currentFrame != null && !_currentFrame.Empty())
                {
                    frameToReprocess = _currentFrame.Clone();
                }
            }

            if (faceToSave == null)
            {
                MessageBox.Show(
                    "Örnek kaydetmek için önce ekranda algılanmış bir yüz bulunmalıdır.",
                    "Yüz Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                frameToReprocess?.Dispose();
                return;
            }

            try
            {
                using (faceToSave)
                {
                    _recognizer.AddSample(faceToSave, label);
                }

                lblStatus.Text = $"Durum: Örnek '{label}' etiketine kaydedildi.";
                UpdateSummaryCards(
                    int.TryParse(lblFaceCount.Text, out int fc) ? fc : 1,
                    label,
                    100.0,
                    _recognizer.SampleCount,
                    _recognizer.LabelCount,
                    _recognizer.GetSampleSummaries());

                if (frameToReprocess != null && (_cameraTask == null || _cameraTask.IsCompleted))
                {
                    ProcessAndDisplayFrame(frameToReprocess);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Örnek kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                frameToReprocess?.Dispose();
            }
        }

        private void btnClearSamples_Click(object sender, EventArgs e)
        {
            var answer = MessageBox.Show(
                "Kayıtlı tüm yüz örneklerini silmek istiyor musunuz?",
                "Kayıtları Temizle",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            _recognizer.ClearSamples();
            lblStatus.Text = "Durum: Kayıtlı tüm örnekler temizlendi.";

            int currentFaces = int.TryParse(lblFaceCount.Text, out int fc) ? fc : 0;
            UpdateSummaryCards(currentFaces, "Kayıtlı örnek yok", 0, 0, 0, _recognizer.GetSampleSummaries());

            Mat frameToReprocess = null;
            lock (_frameLock)
            {
                if (_currentFrame != null && !_currentFrame.Empty())
                {
                    frameToReprocess = _currentFrame.Clone();
                }
            }

            if (frameToReprocess != null && (_cameraTask == null || _cameraTask.IsCompleted))
            {
                using (frameToReprocess)
                {
                    ProcessAndDisplayFrame(frameToReprocess);
                }
            }
            else
            {
                frameToReprocess?.Dispose();
            }
        }

        private void UpdatePictureBox(Bitmap newBitmap)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdatePictureBox(newBitmap)));
                return;
            }

            var oldImage = picCamera.Image;
            picCamera.Image = newBitmap;
            oldImage?.Dispose();
        }

        private void UpdateSummaryCards(
            int faceCount,
            string predictedLabel,
            double confidencePercent,
            int totalSamples,
            int labelCount,
            List<string> sampleSummaries)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateSummaryCards(faceCount, predictedLabel, confidencePercent, totalSamples, labelCount, sampleSummaries)));
                return;
            }

            lblFaceCount.Text = faceCount.ToString();

            if (faceCount == 0)
            {
                lblRecognition.Text = "Yüz yok";
                lblConfidenceValue.Text = "0,0%";
                pbConfidence.Value = 0;
            }
            else if (string.IsNullOrWhiteSpace(predictedLabel) || predictedLabel == "Kayıtlı örnek yok")
            {
                lblRecognition.Text = "Kayıtlı örnek yok";
                lblConfidenceValue.Text = "0,0%";
                pbConfidence.Value = 0;
            }
            else
            {
                int clamped = (int)Math.Max(0, Math.Min(100, Math.Round(confidencePercent)));
                lblRecognition.Text = predictedLabel;
                lblConfidenceValue.Text = $"{confidencePercent:0.0}%";
                pbConfidence.Value = clamped;
            }

            lblSamplesCount.Text = $"{totalSamples} örnek | {labelCount} etiket";

            lstSamples.BeginUpdate();
            lstSamples.Items.Clear();
            if (sampleSummaries != null)
            {
                foreach (var item in sampleSummaries)
                {
                    lstSamples.Items.Add(item);
                }
            }
            lstSamples.EndUpdate();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopCameraLoop();
            _faceCascade?.Dispose();

            lock (_frameLock)
            {
                _currentFrame?.Dispose();
                _lastDetectedGrayFace?.Dispose();
            }

            var oldImage = picCamera.Image;
            picCamera.Image = null;
            oldImage?.Dispose();
        }
    }
}