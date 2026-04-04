using STDERP_EYS.DataAccess;
using STDERP_EYS.Models;
using System;
using System.Windows;

namespace STDERP_EYS.Views
{
    public partial class DegisiklikTalebiEkle : Window
    {
        private readonly DegisiklikTalebiRepository _repo = new DegisiklikTalebiRepository();

        public DegisiklikTalebiEkle()
        {
            InitializeComponent();
        }

        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {
            // Zorunlu alan kontrolü
            if (string.IsNullOrWhiteSpace(txtDokumanAdi.Text))
            {
                MessageBox.Show("Lütfen Doküman Adı alanını doldurun.", "Uyarı",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtDokumanAdi.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTalepEden.Text))
            {
                MessageBox.Show("Lütfen Değişikliği Talep Eden alanını doldurun.", "Uyarı",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtTalepEden.Focus();
                return;
            }

            try
            {
                var talep = new DegisiklikTalebi
                {
                    Tarih                 = dpTarih.SelectedDate,
                    DokumanAdi            = txtDokumanAdi.Text.Trim(),
                    DegisikliginTanimi    = txtDegisikliginTanimi.Text.Trim(),
                    EtkilenenSurec        = txtEtkilenenSurec.Text.Trim(),
                    EtkilenenKaynaklar    = txtEtkilenenKaynaklar.Text.Trim(),
                    RiskDegerlendirmesi   = txtRiskDegerlendirmesi.Text.Trim(),
                    DegisiklikiTalepEden  = txtTalepEden.Text.Trim(),
                    OnayDurumu            = "Beklemede"
                };

                _repo.Add(talep);

                MessageBox.Show("Değişiklik talebi başarıyla kaydedildi.\nOnay durumu: Beklemede", "Başarılı",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında bir hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnIptal_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
