namespace arifproje1
{
    partial class FrmAnaMenu
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAnaMenu));
            this.btnAdminGiris = new System.Windows.Forms.Button();
            this.btnKullaniciGiris = new System.Windows.Forms.Button();
            this.btnKayitOl = new System.Windows.Forms.Button();
            this.lblOtelAdi = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnAdminGiris
            // 
            resources.ApplyResources(this.btnAdminGiris, "btnAdminGiris");
            this.btnAdminGiris.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAdminGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdminGiris.ForeColor = System.Drawing.SystemColors.Control;
            this.btnAdminGiris.Name = "btnAdminGiris";
            this.btnAdminGiris.UseVisualStyleBackColor = false;
            this.btnAdminGiris.Click += new System.EventHandler(this.btnAdminGiris_Click);
            // 
            // btnKullaniciGiris
            // 
            resources.ApplyResources(this.btnKullaniciGiris, "btnKullaniciGiris");
            this.btnKullaniciGiris.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnKullaniciGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKullaniciGiris.ForeColor = System.Drawing.SystemColors.Control;
            this.btnKullaniciGiris.Name = "btnKullaniciGiris";
            this.btnKullaniciGiris.UseVisualStyleBackColor = false;
            this.btnKullaniciGiris.Click += new System.EventHandler(this.btnKullaniciGiris_Click);
            // 
            // btnKayitOl
            // 
            resources.ApplyResources(this.btnKayitOl, "btnKayitOl");
            this.btnKayitOl.BackColor = System.Drawing.Color.Black;
            this.btnKayitOl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKayitOl.ForeColor = System.Drawing.SystemColors.Control;
            this.btnKayitOl.Name = "btnKayitOl";
            this.btnKayitOl.UseVisualStyleBackColor = false;
            this.btnKayitOl.Click += new System.EventHandler(this.btnKayitOl_Click);
            // 
            // lblOtelAdi
            // 
            resources.ApplyResources(this.lblOtelAdi, "lblOtelAdi");
            this.lblOtelAdi.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblOtelAdi.Name = "lblOtelAdi";
            this.lblOtelAdi.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblAciklama
            // 
            resources.ApplyResources(this.lblAciklama, "lblAciklama");
            this.lblAciklama.BackColor = System.Drawing.Color.Transparent;
            this.lblAciklama.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblAciklama.Name = "lblAciklama";
            // 
            // FrmAnaMenu
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.lblOtelAdi);
            this.Controls.Add(this.btnKayitOl);
            this.Controls.Add(this.btnKullaniciGiris);
            this.Controls.Add(this.btnAdminGiris);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmAnaMenu";
            this.Load += new System.EventHandler(this.FrmAnaMenu_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnAdminGiris;
        private System.Windows.Forms.Button btnKullaniciGiris;
        private System.Windows.Forms.Button btnKayitOl;
        private System.Windows.Forms.Label lblOtelAdi;
        private System.Windows.Forms.Label lblAciklama;
    }
}

