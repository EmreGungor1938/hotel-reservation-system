using System;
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
    public partial class FrmGiris : Form
    {
        // Ana menüden seçilen rolü tutar.
        public string secilenRol;


        public FrmGiris()
        {
            InitializeComponent();
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnGirisYap; // Enter tuşuna basıldığında btnGirisYap butonuna tıklanmasını sağlar.
            this.CancelButton = btnGeriDon; // Escape tuşuna basıldığında btnGeriDon butonuna tıklanmasını sağlar.

            // Seçilen role göre form ve ekran başlığını değiştirir.
            if (secilenRol == "kullanici")
            {
                lblBaslik.Text = "KULLANICI GİRİŞİ";
                this.Text = "Arsuzlu Otel - Kullanıcı Girişi";
            }
            else if (secilenRol == "admin")
            {
                lblBaslik.Text = "ADMİN GİRİŞİ";
                this.Text = "Arsuzlu Otel - Admin Girişi";
            }
            else
            {
                // Tanımlı roller dışında bir değer gönderilirse
                // kullanıcıyı bilgilendirir ve giriş formunu kapatır.
                MessageBox.Show("Geçersiz rol seçimi.");
                this.Close();
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            // Ana menüye geri dönmek için formu kapatır.
            this.Close();
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı ve şifre alanlarının boş olmasını engeller.
            if (txtKullaniciAdi.Text == "" || txtSifre.Text == "")
            {
                MessageBox.Show("Kullanıcı adı ve şifre alanları boş bırakılamaz.");
                return;
            }

            // Rol aktarımını test etmek için geçici mesaj. Şifre doğrulama kesinleşince burayı düzenleyeceğiz. 
            MessageBox.Show("Seçilen rol: " + secilenRol);
        }
    }
}
