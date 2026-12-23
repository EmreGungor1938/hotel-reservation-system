using System;
using System.Security.Cryptography;

namespace arifproje1
{
    internal static class SifreIslemleri
    {
        // Şifre özeti oluşturulurken uygulanacak tekrar sayısı.
        private const int Tekrar = 600000;

        // Kullanılan yöntemi ve tekrar sayısını belirtir.
        private const string Etiket = "PBKDF2-SHA256-600000";


        // Kullanıcının girdiği şifrenin özetini oluşturur.
        public static string Olustur(string sifre)
        {
            // Boş veya 64 karakterden uzun şifreleri engeller.
            if (string.IsNullOrWhiteSpace(sifre) || sifre.Length > 64)
            {
                throw new ArgumentException(
                    "Şifre boş olamaz veya 64 karakteri geçemez.");
            }

            // Her kayıt için 16 baytlık rastgele tuz oluşturur.
            using (var islem = new Rfc2898DeriveBytes(
                sifre, 16, Tekrar, HashAlgorithmName.SHA256))
            {
                // Şifreden 32 baytlık bir özet oluşturur.
                byte[] ozet = islem.GetBytes(32);

                // Tuz ve şifre özetini metin biçimine dönüştürür.
                string tuzMetni = Convert.ToBase64String(islem.Salt);
                string ozetMetni = Convert.ToBase64String(ozet);

                // Bilgileri tek bir metin halinde geri döndürür.
                return Etiket + "$" + tuzMetni + "$" + ozetMetni;
            }
        }

        // Girilen şifrenin kayıtlı şifre özetiyle eşleşmesini kontrol eder.
        public static bool Dogrula(string sifre, string kayit)
        {
            // Boş, geçersiz veya çok uzun şifreleri engeller.
            if (string.IsNullOrWhiteSpace(sifre) ||
                sifre.Length > 64 ||
                string.IsNullOrWhiteSpace(kayit))
            {
                return false;
            }

            // Kayıtlı doğrulama bilgisini üç parçaya ayırır.
            string[] parcalar = kayit.Split('$');

            // Kayıt biçiminin doğru olup olmadığını kontrol eder.
            if (parcalar.Length != 3 ||
                parcalar[0] != Etiket ||
                parcalar[1].Length != 24 ||
                parcalar[2].Length != 44)
            {
                return false;
            }

            try
            {
                // Metin halinde saklanan bilgileri bayt dizisine dönüştürür.
                byte[] tuz = Convert.FromBase64String(parcalar[1]);
                byte[] kayitliOzet = Convert.FromBase64String(parcalar[2]);

                // Tuz ve özet uzunluklarını kontrol eder.
                if (tuz.Length != 16 || kayitliOzet.Length != 32)
                {
                    return false;
                }

                // Girilen şifreyi kayıtlı tuz ile tekrar işler.
                using (var islem = new Rfc2898DeriveBytes(
                    sifre, tuz, Tekrar, HashAlgorithmName.SHA256))
                {
                    byte[] yeniOzet = islem.GetBytes(32);

                    // İki şifre özetinin tüm baytlarını karşılaştırır.
                    int fark = 0;

                    for (int i = 0; i < yeniOzet.Length; i++)
                    {
                        fark |= yeniOzet[i] ^ kayitliOzet[i];
                    }

                    // Hiçbir farklılık yoksa şifre doğrudur.
                    return fark == 0;
                }
            }
            catch (FormatException)
            {
                // TXT dosyasındaki doğrulama bilgisi bozuksa girişi engeller.
                return false;
            }
        }
    }
}
