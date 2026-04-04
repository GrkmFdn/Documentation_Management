using STDERP_EYS.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace STDERP_EYS.DataAccess
{
    public class DegisiklikTalebiRepository
    {
        public List<DegisiklikTalebi> GetAll()
        {
            var list = new List<DegisiklikTalebi>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                var query = @"
                    SELECT id, kayit_tarihi, k_olusturan, k_degistiren, degistirme_tarihi,
                           tarih, dokuman_adi, degisikligin_tanimi, etkilenen_surec,
                           etkilenen_kaynaklar, risk_degerlendirmesi, degisikligi_talep_eden, onay_durumu
                    FROM tbl_EysDegisiklikTalepleri
                    ORDER BY id DESC";

                var cmd = new SqlCommand(query, conn);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(MapFromReader(reader));
                    }
                }
            }
            return list;
        }

        public void Add(DegisiklikTalebi t)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                var cmd = new SqlCommand(@"
                    INSERT INTO tbl_EysDegisiklikTalepleri
                        (tarih, dokuman_adi, degisikligin_tanimi, etkilenen_surec,
                         etkilenen_kaynaklar, risk_degerlendirmesi, degisikligi_talep_eden,
                         onay_durumu, k_olusturan)
                    VALUES
                        (@tarih, @dokuman_adi, @degisikligin_tanimi, @etkilenen_surec,
                         @etkilenen_kaynaklar, @risk_degerlendirmesi, @degisikligi_talep_eden,
                         @onay_durumu, @k_olusturan)", conn);

                AddParameters(cmd, t);
                cmd.Parameters.AddWithValue("@k_olusturan", string.IsNullOrEmpty(App.KullaniciAdi) ? (object)DBNull.Value : App.KullaniciAdi);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(DegisiklikTalebi t)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                var cmd = new SqlCommand(@"
                    UPDATE tbl_EysDegisiklikTalepleri SET
                        tarih                    = @tarih,
                        dokuman_adi              = @dokuman_adi,
                        degisikligin_tanimi      = @degisikligin_tanimi,
                        etkilenen_surec          = @etkilenen_surec,
                        etkilenen_kaynaklar      = @etkilenen_kaynaklar,
                        risk_degerlendirmesi     = @risk_degerlendirmesi,
                        degisikligi_talep_eden   = @degisikligi_talep_eden,
                        onay_durumu              = @onay_durumu,
                        k_degistiren             = @k_degistiren,
                        degistirme_tarihi        = GETDATE()
                    WHERE id = @id", conn);

                AddParameters(cmd, t);
                cmd.Parameters.AddWithValue("@k_degistiren", string.IsNullOrEmpty(App.KullaniciAdi) ? (object)DBNull.Value : App.KullaniciAdi);
                cmd.Parameters.AddWithValue("@id", t.Id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                var cmd = new SqlCommand("DELETE FROM tbl_EysDegisiklikTalepleri WHERE id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void AddParameters(SqlCommand cmd, DegisiklikTalebi t)
        {
            cmd.Parameters.AddWithValue("@tarih", t.Tarih.HasValue ? (object)t.Tarih.Value.Date : DBNull.Value);
            cmd.Parameters.AddWithValue("@dokuman_adi", string.IsNullOrEmpty(t.DokumanAdi) ? (object)DBNull.Value : t.DokumanAdi);
            cmd.Parameters.AddWithValue("@degisikligin_tanimi", string.IsNullOrEmpty(t.DegisikliginTanimi) ? (object)DBNull.Value : t.DegisikliginTanimi);
            cmd.Parameters.AddWithValue("@etkilenen_surec", string.IsNullOrEmpty(t.EtkilenenSurec) ? (object)DBNull.Value : t.EtkilenenSurec);
            cmd.Parameters.AddWithValue("@etkilenen_kaynaklar", string.IsNullOrEmpty(t.EtkilenenKaynaklar) ? (object)DBNull.Value : t.EtkilenenKaynaklar);
            cmd.Parameters.AddWithValue("@risk_degerlendirmesi", string.IsNullOrEmpty(t.RiskDegerlendirmesi) ? (object)DBNull.Value : t.RiskDegerlendirmesi);
            cmd.Parameters.AddWithValue("@degisikligi_talep_eden", string.IsNullOrEmpty(t.DegisiklikiTalepEden) ? (object)DBNull.Value : t.DegisiklikiTalepEden);
            cmd.Parameters.AddWithValue("@onay_durumu", string.IsNullOrEmpty(t.OnayDurumu) ? (object)DBNull.Value : t.OnayDurumu);
        }

        private DegisiklikTalebi MapFromReader(SqlDataReader reader)
        {
            return new DegisiklikTalebi
            {
                Id = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0,
                KayitTarihi = reader["kayit_tarihi"] != DBNull.Value ? Convert.ToDateTime(reader["kayit_tarihi"]) : DateTime.MinValue,
                K_Olusturan = reader["k_olusturan"] != DBNull.Value ? reader["k_olusturan"].ToString() : null,
                K_Degistiren = reader["k_degistiren"] != DBNull.Value ? reader["k_degistiren"].ToString() : null,
                DegistirmeTarihi = reader["degistirme_tarihi"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["degistirme_tarihi"]) : null,
                Tarih = reader["tarih"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["tarih"]) : null,
                DokumanAdi = reader["dokuman_adi"] != DBNull.Value ? reader["dokuman_adi"].ToString() : null,
                DegisikliginTanimi = reader["degisikligin_tanimi"] != DBNull.Value ? reader["degisikligin_tanimi"].ToString() : null,
                EtkilenenSurec = reader["etkilenen_surec"] != DBNull.Value ? reader["etkilenen_surec"].ToString() : null,
                EtkilenenKaynaklar = reader["etkilenen_kaynaklar"] != DBNull.Value ? reader["etkilenen_kaynaklar"].ToString() : null,
                RiskDegerlendirmesi = reader["risk_degerlendirmesi"] != DBNull.Value ? reader["risk_degerlendirmesi"].ToString() : null,
                DegisiklikiTalepEden = reader["degisikligi_talep_eden"] != DBNull.Value ? reader["degisikligi_talep_eden"].ToString() : null,
                OnayDurumu = reader["onay_durumu"] != DBNull.Value ? reader["onay_durumu"].ToString() : null,
            };
        }
    }
}
