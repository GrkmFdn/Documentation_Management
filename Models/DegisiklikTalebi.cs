using System;

namespace STDERP_EYS.Models
{
    public class DegisiklikTalebi
    {
        public int Id { get; set; }
        public DateTime KayitTarihi { get; set; }
        public string K_Olusturan { get; set; }
        public string K_Degistiren { get; set; }
        public DateTime? DegistirmeTarihi { get; set; }
        public DateTime? Tarih { get; set; }
        public string DokumanAdi { get; set; }
        public string DegisikliginTanimi { get; set; }
        public string EtkilenenSurec { get; set; }
        public string EtkilenenKaynaklar { get; set; }
        public string RiskDegerlendirmesi { get; set; }
        public string DegisiklikiTalepEden { get; set; }
        public string OnayDurumu { get; set; }
    }
}
