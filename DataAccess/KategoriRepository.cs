using STDERP_EYS.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace STDERP_EYS.DataAccess
{
    public class KategoriRepository
    {
        public List<DokumanKategori> GetAll()
        {
            var list = new List<DokumanKategori>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT id, kayit_tarihi, kategori_adi FROM tbl_EysDokumanKategorileri ORDER BY kategori_adi", conn);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new DokumanKategori
                        {
                            Id = reader.GetInt32(0),
                            KayitTarihi = reader.GetDateTime(1),
                            KategoriAdi = reader.GetString(2)
                        });
                    }
                }
            }
            return list;
        }

        public void Add(DokumanKategori kat)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                var cmd = new SqlCommand("INSERT INTO tbl_EysDokumanKategorileri (kayit_tarihi, kategori_adi) VALUES (@tarih, @ad)", conn);
                cmd.Parameters.AddWithValue("@tarih", DateTime.Now);
                cmd.Parameters.AddWithValue("@ad", kat.KategoriAdi);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(DokumanKategori kat)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                var cmd = new SqlCommand("UPDATE tbl_EysDokumanKategorileri SET kategori_adi = @ad WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@ad", kat.KategoriAdi);
                cmd.Parameters.AddWithValue("@id", kat.Id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                var cmd = new SqlCommand("DELETE FROM tbl_EysDokumanKategorileri WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
