using System;

namespace STDERP_EYS.Models
{
    public class Dokuman
    {
        public int Id { get; set; }
        public DateTime KayitTarihi { get; set; }
        public int KategoriId { get; set; }
        public string KategoriAdi { get; set; } // For UI Display (from JOIN)
        public string DokumanNo { get; set; }
        public string DokumanAdi { get; set; }
        public DateTime? YayinTarihi { get; set; } // Can be null
        public string RevizyonNo { get; set; }
        public DateTime? RevizyonTarihi { get; set; } // Can be null
        public string RevizyonGerekcesi { get; set; }
        public string SaklamaSuresi { get; set; }
        public string DokumanSorumlusu { get; set; }
        public string Hazirlayan { get; set; }
        public string Onaylayan { get; set; }
        public string Departman { get; set; }
        public bool Durumu { get; set; } // Active/Passive
        public string DosyaKlasorYolu { get; set; }
    }
}
