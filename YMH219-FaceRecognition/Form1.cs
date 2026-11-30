using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    public partial class Form1 : Form
    {
        private YuzTanimaServisi _yuzServisi;
        private VideoCapture _kamera;
        private List<YuzTespitSonucu> _sonTespitler = new List<YuzTespitSonucu>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string temelDizin = AppDomain.CurrentDomain.BaseDirectory;
            string cascadeYolu = Path.Combine(temelDizin, "models", "haarcascade_frontalface_default.xml");
            if (!File.Exists(cascadeYolu))
            {
                string ustCascade = Path.GetFullPath(Path.Combine(temelDizin, @"..\..\..\models\haarcascade_frontalface_default.xml"));
                if (File.Exists(ustCascade))
                {
                    cascadeYolu = ustCascade;
                }
            }

            string veriKlasoru = Path.Combine(temelDizin, "dataset");
            if (!Directory.Exists(veriKlasoru))
            {
                string ustVeri = Path.GetFullPath(Path.Combine(temelDizin, @"..\..\..\dataset"));
                if (Directory.Exists(ustVeri))
                {
                    veriKlasoru = ustVeri;
                }
            }

            try
            {
                _yuzServisi = new YuzTanimaServisi(cascadeYolu, veriKlasoru);
                lblDurum.Text = $"Durum: Hazır | Yerel Örnek Sınıf Sayısı: {_yuzServisi.YuklenenSinifSayisi}";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Durum: Model yüklenemedi";
                MessageBox.Show(
                    $"Yüz algılama modeli başlatılamadı:\n{ex.Message}",
                    "Model Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnKameraBaslatDurdur_Click(object sender, EventArgs e)
        {
            if (_yuzServisi == null || !_yuzServisi.ModelHazir)
            {
                MessageBox.Show(
                    "Model dosyası (haarcascade_frontalface_default.xml) bulunamadığı için kamera başlatılamıyor.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (tmrKamera.Enabled)
            {
                KamerayiDurdur();
                lblDurum.Text = "Durum: Kamera durduruldu";
                return;
            }

            try
            {
                _kamera = new VideoCapture(0);
                if (!_kamera.IsOpened())
                {
                    KamerayiDurdur();
                    MessageBox.Show(
                        "Kamera açılamadı. Bağlı bir kamera olduğundan veya başka bir uygulama tarafından kullanılmadığından emin olun.",
                        "Kamera Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                tmrKamera.Start();
                btnKameraBaslatDurdur.Text = "Kamera Durdur";
                lblDurum.Text = "Durum: Kamera aktif (Yüz algılama çalışıyor)";
            }
            catch (Exception ex)
            {
                KamerayiDurdur();
                MessageBox.Show(
                    $"Kamera başlatılırken hata oluştu:\n{ex.Message}",
                    "Kamera Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void tmrKamera_Tick(object sender, EventArgs e)
        {
            if (_kamera == null || !_kamera.IsOpened() || _yuzServisi == null)
            {
                return;
            }

            using Mat kare = new Mat();
            if (!_kamera.Read(kare) || kare.Empty())
            {
                return;
            }

            KareyiIsleVeGoster(kare, "Kamera");
        }

        private void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            if (_yuzServisi == null || !_yuzServisi.ModelHazir)
            {
                MessageBox.Show(
                    "Model dosyası bulunamadığı için görüntü işlenemiyor.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (tmrKamera.Enabled)
            {
                KamerayiDurdur();
            }

            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "Görüntü Dosyası Seç";
            ofd.Filter = "Görüntü Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                using Mat secilenGoruntu = Cv2.ImRead(ofd.FileName, ImreadModes.Color);
                if (secilenGoruntu.Empty())
                {
                    MessageBox.Show(
                        "Seçilen görüntü dosyası okunamadı.",
                        "Dosya Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                KareyiIsleVeGoster(secilenGoruntu, $"Dosya: {Path.GetFileName(ofd.FileName)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Görüntü işlenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnYuzKaydet_Click(object sender, EventArgs e)
        {
            if (_yuzServisi == null || _sonTespitler.Count == 0)
            {
                MessageBox.Show(
                    "Kaydedilecek algılanmış yüz bulunamadı.",
                    "Bilgi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                string ciktiKlasoru = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "detected_faces");
                string mesaj = _yuzServisi.AlgilananYuzleriKaydet(_sonTespitler, ciktiKlasoru);
                lblDurum.Text = $"Durum: {mesaj}";
                MessageBox.Show(mesaj, "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Yüzler kaydedilirken hata oluştu:\n{ex.Message}",
                    "Kayıt Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void KareyiIsleVeGoster(Mat kare, string kaynakEtiketi)
        {
            SonTespitleriTemizle();

            List<YuzTespitSonucu> tespitler = _yuzServisi.GoruntuIsle(kare, true, out Mat isaretliKare);
            _sonTespitler = tespitler;

            using (isaretliKare)
            {
                Image eskiResim = pbGoruntu.Image;
                pbGoruntu.Image = isaretliKare.ToBitmap();
                eskiResim?.Dispose();
            }

            if (tespitler.Count == 0)
            {
                lblDurum.Text = $"Durum: {kaynakEtiketi} | Yüz algılanmadı";
                lblTahmin.Text = "Tahmin ve Güven Skoru: Yüz tespit edilmedi";
                return;
            }

            string ozetler = string.Join(" | ", tespitler.Select(t => t.OzetMetin()));
            lblDurum.Text = $"Durum: {kaynakEtiketi} | {tespitler.Count} yüz algılandı";
            lblTahmin.Text = $"Tahmin ve Güven Skoru: {ozetler}";
        }

        private void KamerayiDurdur()
        {
            tmrKamera.Stop();
            btnKameraBaslatDurdur.Text = "Kamera Başlat";

            if (_kamera != null)
            {
                if (_kamera.IsOpened())
                {
                    _kamera.Release();
                }
                _kamera.Dispose();
                _kamera = null;
            }
        }

        private void SonTespitleriTemizle()
        {
            foreach (YuzTespitSonucu sonuc in _sonTespitler)
            {
                sonuc.Dispose();
            }
            _sonTespitler.Clear();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            KamerayiDurdur();
            SonTespitleriTemizle();
            _yuzServisi?.Dispose();
        }
    }
}