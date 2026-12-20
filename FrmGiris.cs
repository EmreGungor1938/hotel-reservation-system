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
        public FrmGiris()
        {
            InitializeComponent();
        }

        private void FrmGiris_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnGirisYap; // Enter tuşuna basıldığında btnGirisYap butonuna tıklanmasını sağlar.
            this.CancelButton = btnGeriDon; // Escape tuşuna basıldığında btnGeriDon butonuna tıklanmasını sağlar.
        }
    }
}
