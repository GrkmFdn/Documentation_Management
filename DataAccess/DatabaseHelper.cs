using System;
using System.Configuration;
using System.Data.SqlClient;

namespace STDERP_EYS.DataAccess
{
    public static class DatabaseHelper
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        public static void CheckAndInsertMockData()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    var cmdCheck = new SqlCommand("SELECT COUNT(*) FROM tbl_EysDokumanKategorileri", conn);
                    int count = (int)cmdCheck.ExecuteScalar();
                    if (count == 0)
                    {
                        var insertCat = new SqlCommand(@"
                            INSERT INTO tbl_EysDokumanKategorileri (kayit_tarihi, kategori_adi) VALUES 
                            (GETDATE(), 'Prosedür'),
                            (GETDATE(), 'Talimat'),
                            (GETDATE(), 'Form'),
                            (GETDATE(), 'Yönerge')
                        ", conn);
                        insertCat.ExecuteNonQuery();

                        var insertDoc = new SqlCommand(@"
                            INSERT INTO tbl_EysDokumanListesi (kayit_tarihi, kategori_id, dokuman_no, dokuman_adi, yayin_tarihi, revizyon_no, saklama_suresi, dokuman_sorumlusu, hazirlayan, onaylayan, departman, durumu)
                            VALUES
                            (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Prosedür'), 'PR-001', 'Bilgi Güvenliği Prosedürü', GETDATE(), '01', 'Süresiz', 'Bilgi İşlem Müdürü', 'Ahmet Yılmaz', 'Genel Müdür', 'Bilgi İşlem', 1),
                            (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Talimat'), 'TL-005', 'Kullanıcı Şifre Belirleme Talimatı', GETDATE(), '00', '10 Yıl', 'Sistem Uzmanı', 'Ayşe Demir', 'Bilgi İşlem Müdürü', 'Tüm Personel', 1),
                            (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Form'), 'FR-402', 'Ağa Erişim Yetki Talep Formu', GETDATE(), '03', '5 Yıl', 'İnsan Kaynakları', 'Fatma Kaya', 'Birim Müdürü', 'İnsan Kaynakları', 1)
                        ", conn);
                        insertDoc.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
                // Tablolar yoksa veya bağlantı hatalıysa sessizce geç
            }
        }
    }
}
