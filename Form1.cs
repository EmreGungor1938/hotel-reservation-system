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
    public partial class FrmAnaMenu : Form
    {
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
    }
}
