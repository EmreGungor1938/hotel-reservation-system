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
using System.Globalization;

namespace arifproje1
{
    public partial class FrmKayitOl : Form
    {
        // Kullanıcı bilgilerini saklayacak dosya yolu
        string dosyaYolu = Path.Combine(Application.StartupPath, "kullanicilar.txt");
        string[] kullanicilar;

        public FrmKayitOl()
        {
            InitializeComponent();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            // Boş alan kontrolü
            if (txtAdSoyad.Text.Trim() == "" || // Trim() metodu, baştaki ve sondaki boşlukları kaldırır.
                txtEposta.Text.Trim() == "" ||
                txtTelefon.Text.Trim() == "" ||
                txtKullaniciAdi.Text.Trim() == "" ||
                txtSifre.Text.Trim() == "" ||
                txtSifreTekrar.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
                return;
            }

            // Ad Soyad ve Kullanıcı Adı kontrolü
            // Ad soyad kontrolü
            string adSoyad = txtAdSoyad.Text.Trim();

            int harfSayisi = 0;
            for (int i = 0; i < adSoyad.Length; i++)
            {
                if (char.IsLetter(adSoyad[i])) // 1 karakterin harf olup olmadığını kontrol eder.
                {
                    harfSayisi++;
                }
                else if (adSoyad[i] != ' ' &&
                    adSoyad[i] != '-' &&
                    adSoyad[i] != '\'' &&
                    adSoyad[i] != '’')
                {
                    MessageBox.Show("Ad soyad alanında geçersiz karakter bulunmaktadır.");
                    return;
                }
            }
            if (harfSayisi < 2)
            {
                MessageBox.Show("Ad soyad alanında en az 2 harf bulunmalıdır.");
                return;
            }


            //Telefon numarası kontrolü

            string Telefon = txtTelefon.Text.Trim();

            int baslangic = 0;
            if (Telefon[0] == '+')
            {
                baslangic = 1; // '+' işareti varsa başlangıç indeksini 1 olarak ayarlar.
            }
            int rakamSayisi = Telefon.Length - baslangic;

            if (rakamSayisi < 7 || rakamSayisi > 15)
            {
                MessageBox.Show("Telefon numarası 7-15 rakam arasında olmalıdır.");
                return;
            }
            for (int i = baslangic; i < Telefon.Length; i++)
            {
                if (Telefon[i] < '0' || Telefon[i] > '9') // Unicode değerleri kullanarak rakam kontrolü yapıldı.
                {
                    MessageBox.Show("Telefon numarası sadece rakamlardan oluşmalıdır. Başında '+' işareti olabilir.");
                    return;
                }
            }

            // E-posta kontrolü
            string eposta = txtEposta.Text.Trim();

            int etSayisi = 0;
            int etKonumu = -1;
            int noktaKonumu = -1;

            for (int i = 0; i < eposta.Length; i++)
            {
                if (eposta[i] == '@')
                {
                    etSayisi++;
                    etKonumu = i;
                }
                if (eposta[i] == '.')
                {
                    noktaKonumu = i;
                }
                if (eposta[i] == ' ' || eposta[i] == ';')
                {
                    MessageBox.Show("E-posta adresi boşluk veya noktalı virgül içeremez.");
                    return;
                }
            }
            if (etSayisi != 1 ||
                etKonumu < 1 ||
                noktaKonumu <= etKonumu + 1 ||
                noktaKonumu == eposta.Length - 1)
            {
                MessageBox.Show("E-posta adresi geçersiz.Geçerli bir e-posta adresi giriniz.");
                return;
            }

            // Kullanıcı adı biçim kontrolü
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();

            if (kullaniciAdi.Length < 3 || kullaniciAdi.Length > 20)
            {
                MessageBox.Show("Kullanıcı adı 3 ile 20 karakter arasında olmalıdır.");
                return;
            }

            int harfVeyaRakamSayisi = 0;

            for (int i = 0; i < kullaniciAdi.Length; i++)
            {
                if (char.IsLetterOrDigit(kullaniciAdi[i]))
                {
                    harfVeyaRakamSayisi++;
                }
                else if (kullaniciAdi[i] != '_' &&
                         kullaniciAdi[i] != '.')
                {
                    MessageBox.Show("Kullanıcı adı yalnızca harf, rakam, nokta ve alt çizgi içerebilir.");
                    return;
                }
            }

            if (harfVeyaRakamSayisi == 0)
            {
                MessageBox.Show("Kullanıcı adı en az bir harf veya rakam içermelidir.");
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
            //Kullanıcı adı kontrolü
            // Güncel kullanıcı bilgilerini oku
            kullanicilar = File.ReadAllLines(dosyaYolu);

            // Kullanıcı adı kontrolü
            for (int i = 0; i < kullanicilar.Length; i++)
            {
                string[] bilgiler = kullanicilar[i].Split(';');

                if (bilgiler.Length == 7)
                {
                    if (bilgiler[4].Trim().Equals(
                        txtKullaniciAdi.Text.Trim(),
                        StringComparison.OrdinalIgnoreCase)// Büyük /küçük harf duyarsız karşılaştırma yapıyor.
                        )
                    {
                        MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor.");
                        return;
                    }
                    // E-posta benzersizlik kontrolü
                    if (bilgiler[1].Trim().Equals(
                        txtEposta.Text.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Bu e-posta adresi daha önce kullanılmış.");
                        return;
                    }

                }
            }
            // Doğum tarihini gün.ay.yıl biçimine dönüştürür.
            string dogumTarihi = dtpDogumTarihi.Value.ToString("dd.MM.yyyy");

            // Girilen şifrenin güvenli doğrulama bilgisini oluşturur.
            string sifre = SifreIslemleri.Olustur(txtSifre.Text);

            // Kayıt olan kişiye otomatik kullanıcı rolü atanır.
            string rol = "kullanici";

            // 1. Dosya varsa içindeki satır sayısını sayıp 1 ekler, yoksa 1'den başlatır.
            int siraNo = File.Exists(dosyaYolu) ? File.ReadAllLines(dosyaYolu).Length + 1 : 1;

            // Kullanıcı bilgileri birleştirip saklanmasını sağlar.
            string yeniKullanici = siraNo + "-)" + adSoyad + ";" +
                eposta + ";" +
                Telefon + ";" +
                dogumTarihi + ";" +
                kullaniciAdi + ";" +
                sifre + ";" +
                rol;
            // Dosyanın sonuna yeni kullanıcı bilgilerini ekler.
            string dosyaIcerigi = File.ReadAllText(dosyaYolu);// Dosyanın mevcut içeriğini oku

            if (dosyaIcerigi.Length > 0 && !dosyaIcerigi.EndsWith("\n"))
            {
                File.AppendAllText(dosyaYolu, Environment.NewLine); // Dosya içeriği boş değilse ve son satır boş değilse yeni satır ekle
            }

            // Mevcut içeriği silmeden sonuna yeni kullanıcı bilgilerini ekler.
            File.AppendAllText(dosyaYolu, yeniKullanici + Environment.NewLine);

            // Kayıt işlemi tamamlandıktan sonra kullanıcıya bilgi verir.
            MessageBox.Show("Kayıt işlemi başarılı. Kullanıcı girişi yapabilirsiniz.");

            //Kayıt ekranını kapatır ve giriş ekranına yönlendirir.
            this.Close();
        }

        private void FrmKayitOl_Load(object sender, EventArgs e)
        {
            // Kullanıcı dosyası yoksa oluştur
            if (!File.Exists(dosyaYolu))
            {
                File.Create(dosyaYolu).Close();
            }
            // Dosyadaki kullanıcıları oku
            else
            {
                kullanicilar = File.ReadAllLines(dosyaYolu);
            }
        }

        private void btnGeriDon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
