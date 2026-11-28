using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    public class FaceSample
    {
        public string Label { get; set; } = string.Empty;
        public byte[] Pixels { get; set; } = Array.Empty<byte>();
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class RecognitionResult
    {
        public string Label { get; set; } = "Bilinmiyor";
        public double ConfidencePercent { get; set; }
        public bool HasMatch { get; set; }
    }

    public class SimpleFaceRecognizer
    {
        private const int TemplateWidth = 64;
        private const int TemplateHeight = 64;
        private readonly string _storagePath;
        private readonly List<FaceSample> _samples = new List<FaceSample>();

        public SimpleFaceRecognizer(string storagePath)
        {
            _storagePath = storagePath;
            LoadSamples();
        }

        public int SampleCount => _samples.Count;

        public int LabelCount => _samples
            .Select(s => s.Label)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        public IReadOnlyList<FaceSample> Samples => _samples.AsReadOnly();

        public List<string> GetSampleSummaries()
        {
            var list = new List<string>();
            for (int i = 0; i < _samples.Count; i++)
            {
                var s = _samples[i];
                list.Add($"#{i + 1} - {s.Label} ({s.Width}x{s.Height})");
            }
            return list;
        }

        public void ClearSamples()
        {
            _samples.Clear();
            if (File.Exists(_storagePath))
            {
                File.Delete(_storagePath);
            }
        }

        public void AddSample(Mat grayFace, string label)
        {
            if (grayFace == null || grayFace.Empty())
                throw new ArgumentException("Geçerli bir yüz görüntüsü bulunamadı.", nameof(grayFace));

            string cleanLabel = (label ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(cleanLabel))
                throw new ArgumentException("Etiket alanı boş bırakılamaz.", nameof(label));

            using (Mat resized = new Mat())
            using (Mat equalized = new Mat())
            {
                Cv2.Resize(grayFace, resized, new Size(TemplateWidth, TemplateHeight));
                Cv2.EqualizeHist(resized, equalized);

                byte[] buffer = new byte[TemplateWidth * TemplateHeight];
                System.Runtime.InteropServices.Marshal.Copy(equalized.Data, buffer, 0, buffer.Length);

                _samples.Add(new FaceSample
                {
                    Label = cleanLabel,
                    Pixels = buffer,
                    Width = TemplateWidth,
                    Height = TemplateHeight
                });
            }

            SaveSamples();
        }

        public RecognitionResult Predict(Mat grayFace)
        {
            if (grayFace == null || grayFace.Empty() || _samples.Count == 0)
            {
                return new RecognitionResult
                {
                    Label = "Kayıtlı örnek yok",
                    ConfidencePercent = 0,
                    HasMatch = false
                };
            }

            byte[] currentPixels;
            using (Mat resized = new Mat())
            using (Mat equalized = new Mat())
            {
                Cv2.Resize(grayFace, resized, new Size(TemplateWidth, TemplateHeight));
                Cv2.EqualizeHist(resized, equalized);

                currentPixels = new byte[TemplateWidth * TemplateHeight];
                System.Runtime.InteropServices.Marshal.Copy(equalized.Data, currentPixels, 0, currentPixels.Length);
            }

            string bestLabel = "Bilinmiyor";
            double bestSimilarity = -1.0;

            foreach (var sample in _samples)
            {
                if (sample.Pixels == null || sample.Pixels.Length != currentPixels.Length)
                    continue;

                double diffSum = 0.0;
                for (int i = 0; i < currentPixels.Length; i++)
                {
                    diffSum += Math.Abs(currentPixels[i] - sample.Pixels[i]);
                }

                double avgDiff = diffSum / currentPixels.Length;
                double similarity = Math.Max(0.0, Math.Min(100.0, (1.0 - (avgDiff / 255.0)) * 100.0));

                if (similarity > bestSimilarity)
                {
                    bestSimilarity = similarity;
                    bestLabel = sample.Label;
                }
            }

            if (bestSimilarity < 0)
            {
                return new RecognitionResult
                {
                    Label = "Bilinmiyor",
                    ConfidencePercent = 0,
                    HasMatch = false
                };
            }

            return new RecognitionResult
            {
                Label = bestLabel,
                ConfidencePercent = bestSimilarity,
                HasMatch = true
            };
        }

        private void SaveSamples()
        {
            string directory = Path.GetDirectoryName(_storagePath);
            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var writer = new BinaryWriter(File.Create(_storagePath)))
            {
                writer.Write("YMH219_FACE_DB_V1");
                writer.Write(_samples.Count);

                foreach (var sample in _samples)
                {
                    writer.Write(sample.Label);
                    writer.Write(sample.Width);
                    writer.Write(sample.Height);
                    writer.Write(sample.Pixels.Length);
                    writer.Write(sample.Pixels);
                }
            }
        }

        private void LoadSamples()
        {
            _samples.Clear();

            if (!File.Exists(_storagePath))
                return;

            try
            {
                using (var reader = new BinaryReader(File.OpenRead(_storagePath)))
                {
                    string header = reader.ReadString();
                    if (header != "YMH219_FACE_DB_V1")
                        return;

                    int count = reader.ReadInt32();
                    for (int i = 0; i < count; i++)
                    {
                        string label = reader.ReadString();
                        int width = reader.ReadInt32();
                        int height = reader.ReadInt32();
                        int len = reader.ReadInt32();
                        byte[] pixels = reader.ReadBytes(len);

                        if (!string.IsNullOrWhiteSpace(label) && pixels.Length == len && len > 0)
                        {
                            _samples.Add(new FaceSample
                            {
                                Label = label,
                                Width = width,
                                Height = height,
                                Pixels = pixels
                            });
                        }
                    }
                }
            }
            catch
            {
                _samples.Clear();
            }
        }
    }
}