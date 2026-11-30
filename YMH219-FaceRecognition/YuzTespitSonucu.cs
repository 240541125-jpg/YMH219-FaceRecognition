using System;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    public class YuzTespitSonucu : IDisposable
    {
        public Rect SinirKutusu { get; }
        public string Etiket { get; }
        public double GuvenSkoru { get; }
        public Mat KirpilmisYuz { get; }

        public YuzTespitSonucu(Rect sinirKutusu, string etiket, double guvenSkoru, Mat kirpilmisYuz)
        {
            SinirKutusu = sinirKutusu;
            Etiket = string.IsNullOrWhiteSpace(etiket) ? "Bilinmeyen" : etiket;
            GuvenSkoru = Math.Clamp(guvenSkoru, 0.0, 100.0);
            KirpilmisYuz = kirpilmisYuz;
        }

        public string OzetMetin()
        {
            return $"{Etiket} ({GuvenSkoru:F1}%)";
        }

        public void Dispose()
        {
            KirpilmisYuz?.Dispose();
        }
    }
}
