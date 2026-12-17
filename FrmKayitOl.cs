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
    public partial class FrmKayitOl : Form
    {
        public FrmKayitOl()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            // Boş alan kontrolü
            if (txtAdSoyad.Text.Trim() == "" ||
                txtEposta.Text.Trim() == "" ||
                txtTelefon.Text.Trim() == "" ||
                txtKullaniciAdi.Text.Trim() == "" ||
                txtSifre.Text.Trim() == "" ||
                txtSifreTekrar.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            // Şifre eşleşme kontrolü
            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                MessageBox.Show("Şifreler eşleşmiyor.");
                return;
            }

            // Doğum tarihi kontrolü
            if (dtpDogumTarihi.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Doğum tarihi gelecekte olamaz.");
                return;
            }

            
        }
    }
}
