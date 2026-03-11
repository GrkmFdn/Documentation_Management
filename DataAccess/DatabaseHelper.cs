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
                    if (count > 0)
                    {
                        var cmdDeleteDocs = new SqlCommand("DELETE FROM tbl_EysDokumanListesi", conn);
                        cmdDeleteDocs.ExecuteNonQuery();
                        
                        var cmdDeleteCats = new SqlCommand("DELETE FROM tbl_EysDokumanKategorileri", conn);
                        cmdDeleteCats.ExecuteNonQuery();
                        
                        var cmdResetDocIdent = new SqlCommand("DBCC CHECKIDENT ('tbl_EysDokumanListesi', RESEED, 0)", conn);
                        cmdResetDocIdent.ExecuteNonQuery();

                        var cmdResetCatIdent = new SqlCommand("DBCC CHECKIDENT ('tbl_EysDokumanKategorileri', RESEED, 0)", conn);
                        cmdResetCatIdent.ExecuteNonQuery();
                    }
                    
                    var insertCat = new SqlCommand(@"
                        INSERT INTO tbl_EysDokumanKategorileri (kayit_tarihi, kategori_adi) VALUES 
                        (GETDATE(), 'Prosedür'),
                        (GETDATE(), 'Talimat'),
                        (GETDATE(), 'Form'),
                        (GETDATE(), 'Yönerge')
                    ", conn);
                    insertCat.ExecuteNonQuery();

                    var insertDoc = new SqlCommand(@"
                        INSERT INTO tbl_EysDokumanListesi (kayit_tarihi, kategori_id, dokuman_no, dokuman_adi, yayin_tarihi, revizyon_no, revizyon_tarihi, revizyon_gerekcesi, saklama_suresi, dokuman_sorumlusu, hazirlayan, onaylayan, departman, durumu)
                        VALUES
                        (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Prosedür'), 'PR-001', 'Bilgi Güvenliği Prosedürü', '2025-01-10', '01', GETDATE(), 'ISO standartları gereği revize edildi', 'Süresiz', 'Bilgi İşlem Müdürü', 'Ahmet Yılmaz', 'Genel Müdür', 'Bilgi İşlem', 1),
                        (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Talimat'), 'TL-005', 'Kullanıcı Şifre Belirleme Talimatı', '2025-05-15', '00', NULL, NULL, '10 Yıl', 'Sistem Uzmanı', 'Ayşe Demir', 'Bilgi İşlem Müdürü', 'Tüm Personel', 1),
                        (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Form'), 'FR-402', 'Ağa Erişim Yetki Talep Formu', '2024-03-20', '03', '2026-01-05', 'Yeni pozisyonlara göre güncellendi', '5 Yıl', 'İnsan Kaynakları', 'Fatma Kaya', 'Birim Müdürü', 'İnsan Kaynakları', 1),
                        (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Yönerge'), 'YN-101', 'Temiz Masa ve Temiz Ekran Yönergesi', '2023-11-01', '02', '2025-09-12', 'Fiziksel güvenlik maddeleri eklendi', 'Süresiz', 'İdari İşler', 'Canan Yıldız', 'Kurul Başkanı', 'İdari İşler', 1),
                        (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Prosedür'), 'PR-002', 'İş Sürekliliği Acil Durum Prosedürü', '2024-08-30', '04', '2026-02-18', 'Felaket Kurtarma Merkezi adresleri değişti', 'Süresiz', 'BT Koordinatörü', 'Ozan Çelik', 'Yönetim Kurulu', 'Bilgi Teknolojileri', 1),
                        (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Form'), 'FR-410', 'Ziyaretçi Gizlilik Taahhütnamesi', '2025-12-05', '01', '2026-03-01', 'KVKK madde eklentileri yapıldı', '2 Yıl', 'Güvenlik Birimi', 'Kemal Soylu', 'Hukuk Müşaviri', 'Güvenlik/Hukuk', 1),
                        (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Talimat'), 'TL-015', 'Kriptografik Kontroller Talimatı', '2025-07-22', '00', NULL, NULL, '10 Yıl', 'Ağ ve Güvenlik Uzmanı', 'Ahmet Yılmaz', 'Bilgi İşlem Müdürü', 'Bilgi Güvenliği', 1),
                        (GETDATE(), (SELECT TOP 1 id FROM tbl_EysDokumanKategorileri WHERE kategori_adi='Prosedür'), 'PR-006', 'Tedarikçi İlişkileri Güvenliği Prosedürü', '2024-04-10', '01', '2025-10-10', 'Bulut hizmetleri için yeni şartnameler dahil edildi', 'Süresiz', 'Satınalma Müdürü', 'Berna Yıldırım', 'Satınalma Direktörü', 'Satınalma', 1)
                    ", conn);
                    insertDoc.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                // Tablolar yoksa veya bağlantı hatalıysa sessizce geç
            }
        }
    }
}
