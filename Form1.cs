using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace arifproje1
{
    public partial class FrmAnaMenu : Form
    {
        // Oda bilgilerinin saklanacağı dosyanın yolunu belirler.
        string odaDosyaYolu = Path.Combine(Application.StartupPath, "odalar.txt");

        // Rezervasyon bilgilerinin saklanacağı dosyanın yolunu belirler.
        string rezervasyonDosyaYolu = Path.Combine(Application.StartupPath, "rezervasyonlar.txt");

        public FrmAnaMenu()
        {
            InitializeComponent();
        }

        private void btnAdminGiris_Click(object sender, EventArgs e)
        {
            // Giriş formundan yeni bir nesne oluşturur.
            FrmGiris girisFormu = new FrmGiris();

            // Admin rolünü giriş formuna aktarır.
            girisFormu.secilenRol = "admin";

            this.Hide();
            girisFormu.ShowDialog();
            this.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            FrmKayitOl kayitFormu = new FrmKayitOl();
            this.Hide();
            kayitFormu.ShowDialog();
            this.Show();
        }

        private void btnKullaniciGiris_Click(object sender, EventArgs e)
        {
            // Giriş formundan yeni bir nesne oluşturur.
            FrmGiris girisFormu = new FrmGiris();

            // Seçilen rolü giriş formuna aktarır.
            girisFormu.secilenRol = "kullanici";

            // Ana menüyü gizler.
            this.Hide();

            // Giriş ekranını açar ve kapanmasını bekler.
            girisFormu.ShowDialog();

            // Giriş ekranı kapandığında ana menüyü tekrar gösterir.
            this.Show();
        }

        private void FrmAnaMenu_Load(object sender, EventArgs e)
        {
            // Oda dosyası mevcut değilse örnek odaları oluşturur.
            if (!File.Exists(odaDosyaYolu))
            {
                // Oda numarası, oda tipi, kişi sayısı ve gecelik fiyat bilgileri
                string[] odalar =
                {
            "201;Tek kişilik;1;1000",
            "202;Tek kişilik;1;1000",
            "203;Tek kişilik;1;1000",
            "204;Çift kişilik;2;1500",
            "205;Çift kişilik;2;1500",
            "206;Çift kişilik;2;1500",
            "207;İki ayrı yataklı;2;1750",
            "208;İki ayrı yataklı;2;1750",
            "209;Aile odası;4;2500",
            "210;Aile odası;4;2500",
            "211;Süit;2;3500",
            "212;Süit;2;3500"
        };

                // Dizideki her odayı TXT dosyasına ayrı bir satır olarak kaydeder.
                File.WriteAllLines(odaDosyaYolu, odalar);
            }
            // Rezervasyon dosyası mevcut değilse örnek rezervasyonları oluşturur.
            if (!File.Exists(rezervasyonDosyaYolu))
            {
                // Oda numarası, giriş tarihi, çıkış tarihi,
                // misafir, toplam tutar ve rezervasyon durumu
                string[] rezervasyonlar =
                {
        "202;14.12.2026;17.12.2026;ali;3000;Ödendi",
        "203;15.12.2026;18.12.2026;mehmet;3000;Ödendi",
        "207;13.12.2026;16.12.2026;ali;5250;Ödendi",
        "210;16.12.2026;19.12.2026;mehmet;7500;Ödendi",
        "205;21.12.2026;23.12.2026;ali;3000;Ödendi"
    };

                // Örnek rezervasyonları dosyaya ayrı satırlar halinde kaydeder.
                File.WriteAllLines(rezervasyonDosyaYolu, rezervasyonlar);
            }
        }
    }
}
