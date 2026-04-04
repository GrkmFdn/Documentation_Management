using STDERP_EYS.DataAccess;
using STDERP_EYS.Models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace STDERP_EYS.Views
{
    public partial class DegisiklikTalebiDetay : Window
    {
        private readonly DegisiklikTalebiRepository _repo = new DegisiklikTalebiRepository();
        private readonly DegisiklikTalebi _mevcutTalep;  // null ise Yeni kayıt

        //  Yeni kayıt ekranı
        public DegisiklikTalebiDetay()
        {
            InitializeComponent();
            _mevcutTalep = null;

            txtBaslik.Text    = "Yeni Değişiklik Talebi";
            txtAltBaslik.Text = "Yeni bir değişiklik talebi oluşturun.";

            // Varsayılan: Beklemede
            SetOnayDurumu("Beklemede");
        }

        //  Düzenleme ekranı 
        public DegisiklikTalebiDetay(DegisiklikTalebi talep)
        {
            InitializeComponent();
            _mevcutTalep = talep;

            txtBaslik.Text    = "Değişiklik Talebi Düzenle";
            txtAltBaslik.Text = $"Kayıt ID: {talep.Id}";

            // Mevcut değerleri forma doldur
            dpTarih.SelectedDate             = talep.Tarih;
            txtDokumanAdi.Text               = talep.DokumanAdi;
            txtDegisikliginTanimi.Text        = talep.DegisikliginTanimi;
            txtEtkilenenSurec.Text            = talep.EtkilenenSurec;
            txtEtkilenenKaynaklar.Text        = talep.EtkilenenKaynaklar;
            txtRiskDegerlendirmesi.Text        = talep.RiskDegerlendirmesi;
            txtTalepEden.Text                 = talep.DegisiklikiTalepEden;
            SetOnayDurumu(talep.OnayDurumu);
        }

        //  ComboBox seçimi 
        private void SetOnayDurumu(string deger)
        {
            foreach (ComboBoxItem item in cmbOnayDurumu.Items)
            {
                if (item.Content?.ToString() == deger)
                {
                    cmbOnayDurumu.SelectedItem = item;
                    return;
                }
            }
            cmbOnayDurumu.SelectedIndex = 0; // bulunamazsa Beklemede
        }

        //  Kaydet 
        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {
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

            string onayDurumu = (cmbOnayDurumu.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Beklemede";

            try
            {
                if (_mevcutTalep == null)
                {
                    //  Yeni kayıt 
                    var yeni = new DegisiklikTalebi
                    {
                        Tarih                 = dpTarih.SelectedDate,
                        DokumanAdi            = txtDokumanAdi.Text.Trim(),
                        DegisikliginTanimi    = txtDegisikliginTanimi.Text.Trim(),
                        EtkilenenSurec        = txtEtkilenenSurec.Text.Trim(),
                        EtkilenenKaynaklar    = txtEtkilenenKaynaklar.Text.Trim(),
                        RiskDegerlendirmesi   = txtRiskDegerlendirmesi.Text.Trim(),
                        DegisiklikiTalepEden  = txtTalepEden.Text.Trim(),
                        OnayDurumu            = onayDurumu
                    };
                    _repo.Add(yeni);
                    MessageBox.Show("Değişiklik talebi başarıyla kaydedildi.", "Başarılı",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    //  Mevcut kaydı güncelle 
                    _mevcutTalep.Tarih                = dpTarih.SelectedDate;
                    _mevcutTalep.DokumanAdi           = txtDokumanAdi.Text.Trim();
                    _mevcutTalep.DegisikliginTanimi   = txtDegisikliginTanimi.Text.Trim();
                    _mevcutTalep.EtkilenenSurec       = txtEtkilenenSurec.Text.Trim();
                    _mevcutTalep.EtkilenenKaynaklar   = txtEtkilenenKaynaklar.Text.Trim();
                    _mevcutTalep.RiskDegerlendirmesi  = txtRiskDegerlendirmesi.Text.Trim();
                    _mevcutTalep.DegisiklikiTalepEden = txtTalepEden.Text.Trim();
                    _mevcutTalep.OnayDurumu           = onayDurumu;

                    _repo.Update(_mevcutTalep);
                    MessageBox.Show("Değişiklik talebi başarıyla güncellendi.", "Başarılı",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem sırasında bir hata oluştu:\n" + ex.Message, "Hata",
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
