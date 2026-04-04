using STDERP_EYS.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace STDERP_EYS.DataAccess
{
    public class DokumanRepository
    {
        public List<Dokuman> GetAll()
        {
            var list = new List<Dokuman>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                var query = @"
                    SELECT 
                        d.id, d.kayit_tarihi, d.kategori_id, k.kategori_adi, 
                        d.dokuman_no, d.dokuman_adi, d.yayin_tarihi, 
                        d.revizyon_no, d.revizyon_tarihi, d.revizyon_gerekcesi, 
                        d.saklama_suresi, d.dokuman_sorumlusu, d.hazirlayan, 
                        d.onaylayan, d.departman, d.durumu, d.dosya_klasor_yolu
                    FROM tbl_EysDokumanListesi d
                    INNER JOIN tbl_EysDokumanKategorileri k ON d.kategori_id = k.id
                    ORDER BY d.id, d.dokuman_no ";

                var cmd = new SqlCommand(query, conn);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Dokuman
                        {
                            Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                            KayitTarihi = reader["kayit_tarihi"] != DBNull.Value ? Convert.ToDateTime(reader["kayit_tarihi"]) : DateTime.MinValue,
                            KategoriId = reader["kategori_id"] != DBNull.Value ? Convert.ToInt32(reader["kategori_id"]) : 0,
                            KategoriAdi = reader["kategori_adi"] != DBNull.Value ? reader["kategori_adi"].ToString() : string.Empty,
                            DokumanNo = reader["dokuman_no"] != DBNull.Value ? reader["dokuman_no"].ToString() : null,
                            DokumanAdi = reader["dokuman_adi"] != DBNull.Value ? reader["dokuman_adi"].ToString() : null,
                            YayinTarihi = reader["yayin_tarihi"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["yayin_tarihi"]) : null,
                            RevizyonNo = reader["revizyon_no"] != DBNull.Value ? reader["revizyon_no"].ToString() : null,
                            RevizyonTarihi = reader["revizyon_tarihi"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["revizyon_tarihi"]) : null,
                            RevizyonGerekcesi = reader["revizyon_gerekcesi"] != DBNull.Value ? reader["revizyon_gerekcesi"].ToString() : null,
                            SaklamaSuresi = reader["saklama_suresi"] != DBNull.Value ? reader["saklama_suresi"].ToString() : null,
                            DokumanSorumlusu = reader["dokuman_sorumlusu"] != DBNull.Value ? reader["dokuman_sorumlusu"].ToString() : null,
                            Hazirlayan = reader["hazirlayan"] != DBNull.Value ? reader["hazirlayan"].ToString() : null,
                            Onaylayan = reader["onaylayan"] != DBNull.Value ? reader["onaylayan"].ToString() : null,
                            Departman = reader["departman"] != DBNull.Value ? reader["departman"].ToString() : null,
                            Durumu = reader["durumu"] != DBNull.Value ? Convert.ToBoolean(reader["durumu"]) : false,
                            DosyaKlasorYolu = reader["dosya_klasor_yolu"] != DBNull.Value ? reader["dosya_klasor_yolu"].ToString() : null
                        });
                    }
                }
            }
            return list;
        }

        public void Add(Dokuman d)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                var cmd = new SqlCommand(@"
                    INSERT INTO tbl_EysDokumanListesi 
                    (kayit_tarihi, kategori_id, dokuman_no, dokuman_adi, yayin_tarihi, 
                     revizyon_no, revizyon_tarihi, revizyon_gerekcesi, saklama_suresi, 
                     dokuman_sorumlusu, hazirlayan, onaylayan, departman, durumu, dosya_klasor_yolu, k_olusturan) 
                    VALUES 
                    (@kayit_tarihi, @kategori_id, @dokuman_no, @dokuman_adi, @yayin_tarihi, 
                     @revizyon_no, @revizyon_tarihi, @revizyon_gerekcesi, @saklama_suresi, 
                     @dokuman_sorumlusu, @hazirlayan, @onaylayan, @departman, @durumu, @dosya_klasor_yolu, @kullanici_adi)", conn);

                AddParameters(cmd, d);
                cmd.Parameters.AddWithValue("@kayit_tarihi", DateTime.Now);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Dokuman d)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                var cmd = new SqlCommand(@"
                    UPDATE tbl_EysDokumanListesi SET 
                        kategori_id = @kategori_id, 
                        dokuman_no = @dokuman_no, 
                        dokuman_adi = @dokuman_adi, 
                        yayin_tarihi = @yayin_tarihi, 
                        revizyon_no = @revizyon_no, 
                        revizyon_tarihi = @revizyon_tarihi, 
                        revizyon_gerekcesi = @revizyon_gerekcesi, 
                        saklama_suresi = @saklama_suresi, 
                        dokuman_sorumlusu = @dokuman_sorumlusu, 
                        hazirlayan = @hazirlayan, 
                        onaylayan = @onaylayan, 
                        departman = @departman, 
                        durumu = @durumu, 
                        dosya_klasor_yolu = @dosya_klasor_yolu,
                        k_degistiren = @kullanici_adi, 
                        degistirme_tarihi = GETDATE() 
                    WHERE id = @id", conn);

                AddParameters(cmd, d);
                cmd.Parameters.AddWithValue("@id", d.Id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                var cmd = new SqlCommand("DELETE FROM tbl_EysDokumanListesi WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void AddParameters(SqlCommand cmd, Dokuman d)
        {
            cmd.Parameters.AddWithValue("@kategori_id", d.KategoriId);
            cmd.Parameters.AddWithValue("@dokuman_no", string.IsNullOrEmpty(d.DokumanNo) ? (object)DBNull.Value : d.DokumanNo);
            cmd.Parameters.AddWithValue("@dokuman_adi", string.IsNullOrEmpty(d.DokumanAdi) ? (object)DBNull.Value : d.DokumanAdi);
            cmd.Parameters.AddWithValue("@yayin_tarihi", d.YayinTarihi.HasValue ? (object)d.YayinTarihi.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@revizyon_no", string.IsNullOrEmpty(d.RevizyonNo) ? (object)DBNull.Value : d.RevizyonNo);
            cmd.Parameters.AddWithValue("@revizyon_tarihi", d.RevizyonTarihi.HasValue ? (object)d.RevizyonTarihi.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@revizyon_gerekcesi", string.IsNullOrEmpty(d.RevizyonGerekcesi) ? (object)DBNull.Value : d.RevizyonGerekcesi);
            cmd.Parameters.AddWithValue("@saklama_suresi", string.IsNullOrEmpty(d.SaklamaSuresi) ? (object)DBNull.Value : d.SaklamaSuresi);
            cmd.Parameters.AddWithValue("@dokuman_sorumlusu", string.IsNullOrEmpty(d.DokumanSorumlusu) ? (object)DBNull.Value : d.DokumanSorumlusu);
            cmd.Parameters.AddWithValue("@hazirlayan", string.IsNullOrEmpty(d.Hazirlayan) ? (object)DBNull.Value : d.Hazirlayan);
            cmd.Parameters.AddWithValue("@onaylayan", string.IsNullOrEmpty(d.Onaylayan) ? (object)DBNull.Value : d.Onaylayan);
            cmd.Parameters.AddWithValue("@departman", string.IsNullOrEmpty(d.Departman) ? (object)DBNull.Value : d.Departman);
            cmd.Parameters.AddWithValue("@durumu", d.Durumu);
            cmd.Parameters.AddWithValue("@dosya_klasor_yolu", string.IsNullOrEmpty(d.DosyaKlasorYolu) ? (object)DBNull.Value : d.DosyaKlasorYolu);
            cmd.Parameters.AddWithValue("@kullanici_adi", string.IsNullOrEmpty(App.KullaniciAdi) ? (object)DBNull.Value : App.KullaniciAdi);
        }
    }
}
