using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;
using CvPoint = OpenCvSharp.Point;
using CvSize = OpenCvSharp.Size;

namespace YMH219_FaceRecognition
{
    public class YuzTanimaServisi : IDisposable
    {
        private readonly CascadeClassifier _yuzSiniflandirici;
        private readonly Dictionary<string, List<Mat>> _yerelOrnekler = new Dictionary<string, List<Mat>>(StringComparer.OrdinalIgnoreCase);
        private bool _disposed;

        public bool ModelHazir { get; }
        public int YuklenenSinifSayisi => _yerelOrnekler.Count;

        public YuzTanimaServisi(string cascadeYolu, string veriKlasoru)
        {
            if (string.IsNullOrWhiteSpace(cascadeYolu) || !File.Exists(cascadeYolu))
            {
                ModelHazir = false;
                throw new FileNotFoundException($"Yüz algılama model dosyası bulunamadı: {cascadeYolu}", cascadeYolu);
            }

            _yuzSiniflandirici = new CascadeClassifier(cascadeYolu);
            if (_yuzSiniflandirici.Empty())
            {
                ModelHazir = false;
                throw new InvalidOperationException("CascadeClassifier modeli yüklenemedi veya dosya bozuk.");
            }

            ModelHazir = true;
            YerelVeriSetiniYukle(veriKlasoru);
        }

        public void YerelVeriSetiniYukle(string veriKlasoru)
        {
            TemizleVeriSeti();

            if (string.IsNullOrWhiteSpace(veriKlasoru) || !Directory.Exists(veriKlasoru))
            {
                return;
            }

            string[] uzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };

            foreach (string sinifKlasoru in Directory.GetDirectories(veriKlasoru))
            {
                string etiket = Path.GetFileName(sinifKlasoru);
                var ornekListesi = new List<Mat>();

                foreach (string dosya in Directory.GetFiles(sinifKlasoru))
                {
                    if (!uzantilar.Contains(Path.GetExtension(dosya).ToLowerInvariant()))
                    {
                        continue;
                    }

                    Mat goruntu = Cv2.ImRead(dosya, ImreadModes.Grayscale);
                    if (goruntu.Empty())
                    {
                        goruntu.Dispose();
                        continue;
                    }

                    Mat boyutlanmis = new Mat();
                    Cv2.Resize(goruntu, boyutlanmis, new CvSize(100, 100));
                    Cv2.EqualizeHist(boyutlanmis, boyutlanmis);
                    ornekListesi.Add(boyutlanmis);
                    goruntu.Dispose();
                }

                if (ornekListesi.Count > 0)
                {
                    _yerelOrnekler[etiket] = ornekListesi;
                }
            }
        }

        public List<YuzTespitSonucu> GoruntuIsle(Mat kaynakKare, bool isaretliKareOlustur, out Mat isaretliKare)
        {
            isaretliKare = new Mat();
            var sonuclar = new List<YuzTespitSonucu>();

            if (!ModelHazir || kaynakKare == null || kaynakKare.Empty())
            {
                return sonuclar;
            }

            using Mat gri = new Mat();
            if (kaynakKare.Channels() == 1)
            {
                kaynakKare.CopyTo(gri);
            }
            else
            {
                Cv2.CvtColor(kaynakKare, gri, ColorConversionCodes.BGR2GRAY);
            }

            Cv2.EqualizeHist(gri, gri);

            Rect[] yuzler = _yuzSiniflandirici.DetectMultiScale(
                gri,
                scaleFactor: 1.15,
                minNeighbors: 4,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: new CvSize(60, 60));

            if (isaretliKareOlustur)
            {
                isaretliKare = kaynakKare.Clone();
            }

            foreach (Rect rect in yuzler)
            {
                using Mat yuzGri = new Mat(gri, rect);
                using Mat normalizeYuz = new Mat();
                Cv2.Resize(yuzGri, normalizeYuz, new CvSize(100, 100));
                Cv2.EqualizeHist(normalizeYuz, normalizeYuz);

                Mat kirpilmisKopya = new Mat(kaynakKare, rect).Clone();
                (string etiket, double guven) = EtiketVeGuvenHesapla(normalizeYuz);

                var sonuc = new YuzTespitSonucu(rect, etiket, guven, kirpilmisKopya);
                sonuclar.Add(sonuc);

                if (isaretliKareOlustur)
                {
                    Cv2.Rectangle(isaretliKare, rect, Scalar.LimeGreen, 2);
                    string yazi = sonuc.OzetMetin();
                    CvPoint metinKonumu = new CvPoint(rect.X, Math.Max(20, rect.Y - 8));
                    Cv2.PutText(
                        isaretliKare,
                        yazi,
                        metinKonumu,
                        HersheyFonts.HersheySimplex,
                        0.6,
                        Scalar.LimeGreen,
                        2);
                }
            }

            return sonuclar;
        }

        private (string etiket, double guven) EtiketVeGuvenHesapla(Mat adayYuz)
        {
            if (_yerelOrnekler.Count == 0)
            {
                return ("Yerel Örnek Yok", 0.0);
            }

            using Mat adayHist = HistogramHesapla(adayYuz);
            string enIyiEtiket = "Bilinmeyen";
            double enYuksekBenzerlik = -1.0;

            foreach (var kvp in _yerelOrnekler)
            {
                foreach (Mat ornekYuz in kvp.Value)
                {
                    using Mat ornekHist = HistogramHesapla(ornekYuz);
                    double korelasyon = Cv2.CompareHist(adayHist, ornekHist, HistCompMethods.Correl);
                    if (korelasyon > enYuksekBenzerlik)
                    {
                        enYuksekBenzerlik = korelasyon;
                        enIyiEtiket = kvp.Key;
                    }
                }
            }

            double yuzde = Math.Clamp(((enYuksekBenzerlik + 1.0) / 2.0) * 100.0, 0.0, 100.0);
            if (yuzde < 55.0)
            {
                return ("Bilinmeyen", yuzde);
            }

            return (enIyiEtiket, yuzde);
        }

        private static Mat HistogramHesapla(Mat griYuz)
        {
            int[] histSize = { 64 };
            Rangef[] ranges = { new Rangef(0, 256) };
            Mat hist = new Mat();
            Cv2.CalcHist(new[] { griYuz }, new[] { 0 }, null, hist, 1, histSize, ranges);
            Cv2.Normalize(hist, hist, 0, 1, NormTypes.MinMax);
            return hist;
        }

        public string AlgilananYuzleriKaydet(IEnumerable<YuzTespitSonucu> yuzler, string ciktiKlasoru)
        {
            var liste = yuzler?.ToList() ?? new List<YuzTespitSonucu>();
            if (liste.Count == 0)
            {
                throw new InvalidOperationException("Kaydedilecek algılanmış yüz bulunamadı.");
            }

            Directory.CreateDirectory(ciktiKlasoru);
            int kaydedilen = 0;

            for (int i = 0; i < liste.Count; i++)
            {
                var yuz = liste[i];
                if (yuz.KirpilmisYuz == null || yuz.KirpilmisYuz.Empty())
                {
                    continue;
                }

                string guvenliEtiket = string.Concat(yuz.Etiket.Where(c => !Path.GetInvalidFileNameChars().Contains(c))).Replace(' ', '_');
                string dosyaAdi = $"{DateTime.Now:yyyyMMdd_HHmmss_fff}_{guvenliEtiket}_{i + 1}.png";
                string tamYol = Path.Combine(ciktiKlasoru, dosyaAdi);
                Cv2.ImWrite(tamYol, yuz.KirpilmisYuz);
                kaydedilen++;
            }

            return $"{kaydedilen} yüz görüntüsü '{ciktiKlasoru}' klasörüne kaydedildi.";
        }

        private void TemizleVeriSeti()
        {
            foreach (var liste in _yerelOrnekler.Values)
            {
                foreach (Mat mat in liste)
                {
                    mat.Dispose();
                }
                liste.Clear();
            }
            _yerelOrnekler.Clear();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            TemizleVeriSeti();
            _yuzSiniflandirici?.Dispose();
        }
    }
}