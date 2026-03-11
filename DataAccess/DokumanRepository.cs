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
                    ORDER BY d.dokuman_adi";

                var cmd = new SqlCommand(query, conn);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Dokuman
                        {
                            Id = reader.GetInt32(0),
                            KayitTarihi = reader.GetDateTime(1),
                            KategoriId = reader.GetInt32(2),
                            KategoriAdi = reader.GetString(3),
                            DokumanNo = reader.IsDBNull(4) ? null : reader.GetString(4),
                            DokumanAdi = reader.IsDBNull(5) ? null : reader.GetString(5),
                            YayinTarihi = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                            RevizyonNo = reader.IsDBNull(7) ? null : reader.GetString(7),
                            RevizyonTarihi = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8),
                            RevizyonGerekcesi = reader.IsDBNull(9) ? null : reader.GetString(9),
                            SaklamaSuresi = reader.IsDBNull(10) ? null : reader.GetString(10),
                            DokumanSorumlusu = reader.IsDBNull(11) ? null : reader.GetString(11),
                            Hazirlayan = reader.IsDBNull(12) ? null : reader.GetString(12),
                            Onaylayan = reader.IsDBNull(13) ? null : reader.GetString(13),
                            Departman = reader.IsDBNull(14) ? null : reader.GetString(14),
                            Durumu = reader.GetBoolean(15),
                            DosyaKlasorYolu = reader.IsDBNull(16) ? null : reader.GetString(16)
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
                     dokuman_sorumlusu, hazirlayan, onaylayan, departman, durumu, dosya_klasor_yolu) 
                    VALUES 
                    (@kayit_tarihi, @kategori_id, @dokuman_no, @dokuman_adi, @yayin_tarihi, 
                     @revizyon_no, @revizyon_tarihi, @revizyon_gerekcesi, @saklama_suresi, 
                     @dokuman_sorumlusu, @hazirlayan, @onaylayan, @departman, @durumu, @dosya_klasor_yolu)", conn);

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
                        dosya_klasor_yolu = @dosya_klasor_yolu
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
        }
    }
}
