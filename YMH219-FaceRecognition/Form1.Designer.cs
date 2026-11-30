using System;
using System.Drawing;
using System.Windows.Forms;
using WinTimer = System.Windows.Forms.Timer;

namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox pbGoruntu;
        private Button btnKameraBaslatDurdur;
        private Button btnGoruntuSec;
        private Button btnYuzKaydet;
        private Label lblDurum;
        private Label lblTahmin;
        private System.Windows.Forms.Timer tmrKamera;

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
            this.components = new System.ComponentModel.Container();
            this.pbGoruntu = new PictureBox();
            this.btnKameraBaslatDurdur = new Button();
            this.btnGoruntuSec = new Button();
            this.btnYuzKaydet = new Button();
            this.lblDurum = new Label();
            this.lblTahmin = new Label();
            this.tmrKamera = new System.Windows.Forms.Timer(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.pbGoruntu)).BeginInit();
            this.SuspendLayout();

            // pbGoruntu
            this.pbGoruntu.BackColor = Color.FromArgb(30, 30, 30);
            this.pbGoruntu.BorderStyle = BorderStyle.FixedSingle;
            this.pbGoruntu.Location = new Point(16, 16);
            this.pbGoruntu.Size = new Size(760, 440);
            this.pbGoruntu.SizeMode = PictureBoxSizeMode.Zoom;

            // btnKameraBaslatDurdur
            this.btnKameraBaslatDurdur.Location = new Point(16, 470);
            this.btnKameraBaslatDurdur.Size = new Size(165, 36);
            this.btnKameraBaslatDurdur.Text = "Kamera Başlat";
            this.btnKameraBaslatDurdur.Click += new EventHandler(this.btnKameraBaslatDurdur_Click);

            // btnGoruntuSec
            this.btnGoruntuSec.Location = new Point(193, 470);
            this.btnGoruntuSec.Size = new Size(145, 36);
            this.btnGoruntuSec.Text = "Görüntü Seç";
            this.btnGoruntuSec.Click += new EventHandler(this.btnGoruntuSec_Click);

            // btnYuzKaydet
            this.btnYuzKaydet.Location = new Point(350, 470);
            this.btnYuzKaydet.Size = new Size(165, 36);
            this.btnYuzKaydet.Text = "Yüzleri Kaydet";
            this.btnYuzKaydet.Click += new EventHandler(this.btnYuzKaydet_Click);

            // lblDurum
            this.lblDurum.AutoSize = false;
            this.lblDurum.BackColor = Color.FromArgb(240, 244, 248);
            this.lblDurum.BorderStyle = BorderStyle.FixedSingle;
            this.lblDurum.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblDurum.Location = new Point(16, 518);
            this.lblDurum.Size = new Size(760, 28);
            this.lblDurum.Text = "Durum: Hazır";
            this.lblDurum.TextAlign = ContentAlignment.MiddleLeft;

            // lblTahmin
            this.lblTahmin.AutoSize = false;
            this.lblTahmin.BackColor = Color.FromArgb(232, 245, 233);
            this.lblTahmin.BorderStyle = BorderStyle.FixedSingle;
            this.lblTahmin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTahmin.Location = new Point(16, 552);
            this.lblTahmin.Size = new Size(760, 28);
            this.lblTahmin.Text = "Tahmin ve Güven Skoru: Henüz yüz algılanmadı";
            this.lblTahmin.TextAlign = ContentAlignment.MiddleLeft;

            // tmrKamera
            this.tmrKamera.Interval = 33;
            this.tmrKamera.Tick += new EventHandler(this.tmrKamera_Tick);

            // Form1
            this.ClientSize = new Size(792, 596);
            this.Controls.Add(this.pbGoruntu);
            this.Controls.Add(this.btnKameraBaslatDurdur);
            this.Controls.Add(this.btnGoruntuSec);
            this.Controls.Add(this.btnYuzKaydet);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.lblTahmin);
            this.FormClosing += new FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new EventHandler(this.Form1_Load);
            this.Name = "Form1";
            this.Text = "YMH219 - OpenCV Yüz Algılama ve Tanıma";

            ((System.ComponentModel.ISupportInitialize)(this.pbGoruntu)).EndInit();
            this.ResumeLayout(false);
        }
    }
}