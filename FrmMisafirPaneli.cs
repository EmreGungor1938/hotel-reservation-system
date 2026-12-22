using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
namespace arifproje1
{
    public partial class FrmMisafirPaneli : Form
    {
        // Oda bilgilerinin bulunduğu dosyanın yolunu belirler.
        string odaDosyaYolu = Path.Combine(Application.StartupPath, "odalar.txt");

        // Rezervasyon bilgilerinin bulunduğu dosyanın yolunu belirler.
        string rezervasyonDosyaYolu = Path.Combine(Application.StartupPath, "rezervasyonlar.txt");

        // Dosyalardan okunan kayıtları tutar.
        string[] odalar;
        string[] rezervasyonlar;

        // Misafirin seçtiği odanın numarasını tutar.
        string secilenOdaNo = "";

        // Rezervasyon hesaplamalarında kullanılacak değişkenler.
        int geceSayisi = 0;
        decimal gecelikFiyat = 0;
        decimal toplamTutar = 0;

        public FrmMisafirPaneli()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {

        }

        private void lblKoridor_Click(object sender, EventArgs e)
        {

        }

        private void FrmMisafirPaneli_Load(object sender, EventArgs e)
        {
            // Güncel oda bilgilerini dosyadan okur.
            odalar = File.ReadAllLines(odaDosyaYolu);

            // Güncel rezervasyonları dosyadan okur.
            rezervasyonlar = File.ReadAllLines(rezervasyonDosyaYolu);

            // Giriş tarihini bugün olarak belirler.
            dtpGirisTarihi.Value = DateTime.Today;

            // Çıkış tarihini yarın olarak belirler.
            dtpCikisTarihi.Value = DateTime.Today.AddDays(1);

            // Oda seçilmeden rezervasyon yapılmasını engeller.
            btnRezervasyonYap.Enabled = false;

            // Başlangıçta rezervasyon bilgilerini sıfırlar.
            lblGeceSayisi.Text = "Gece Sayısı: 1";
            lblSecilenOda.Text = "Seçilen Oda: -";
            lblFiyatHesabi.Text = "1 Gece x 0 TL";
            lblToplamTutar.Text = "Toplam: 0 TL";
            lblOdaBilgisi.Text = "Henüz bir oda seçilmedi.";

            geceSayisi = 1;

        }

        private void dtpGirisTarihi_ValueChanged(object sender, EventArgs e)
        {
            // Seçilen giriş ve çıkış tarihlerini saat bilgisi olmadan alır.
            DateTime girisTarihi = dtpGirisTarihi.Value.Date;
            DateTime cikisTarihi = dtpCikisTarihi.Value.Date;

            // Çıkış tarihinin giriş tarihinden sonra olmasını kontrol eder.
            if (cikisTarihi > girisTarihi)
            {
                // İki tarih arasındaki gece sayısını hesaplar.
                geceSayisi = (cikisTarihi - girisTarihi).Days;

                // Hesaplanan gece sayısını ekranda gösterir.
                lblGeceSayisi.Text = "Gece Sayısı: " + geceSayisi;
            }
            else
            {
                // Geçersiz tarih seçiminde gece sayısını sıfırlar.
                geceSayisi = 0;

                lblGeceSayisi.Text = "Gece Sayısı: 0";
            }

            // Tarihler değiştiğinde önceki oda seçimini temizler.
            secilenOdaNo = "";
            gecelikFiyat = 0;
            toplamTutar = 0;

            // Rezervasyon bilgilerini başlangıç durumuna döndürür.
            lblSecilenOda.Text = "Seçilen Oda: -";
            lblFiyatHesabi.Text = geceSayisi + " Gece x 0 TL";
            lblToplamTutar.Text = "Toplam: 0 TL";
            lblOdaBilgisi.Text = "Henüz bir oda seçilmedi.";

            // Yeniden oda seçilene kadar rezervasyon yapılmasını engeller.
            btnRezervasyonYap.Enabled = false;
        }

        private void btnMusaitOdalariGoster_Click(object sender, EventArgs e)
        {
            // Geçersiz tarih aralığında oda sorgulamasını engeller.
            if (dtpCikisTarihi.Value.Date <= dtpGirisTarihi.Value.Date)
            {
                MessageBox.Show("Çıkış tarihi giriş tarihinden sonra olmalıdır.");
                return;
            }

            // Güncel oda ve rezervasyon bilgilerini okur.
            odalar = File.ReadAllLines(odaDosyaYolu);
            rezervasyonlar = File.ReadAllLines(rezervasyonDosyaYolu);
        }
    }
}
