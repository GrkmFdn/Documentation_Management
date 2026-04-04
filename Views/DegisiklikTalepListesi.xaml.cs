using STDERP_EYS.DataAccess;
using STDERP_EYS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace STDERP_EYS.Views
{
    public partial class DegisiklikTalepListesi : Window
    {
        private readonly DegisiklikTalebiRepository _repo = new DegisiklikTalebiRepository();
        private List<DegisiklikTalebi> _allTalepler;

        public DegisiklikTalepListesi()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _allTalepler = _repo.GetAll();
                FilterData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıtlar yüklenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterData()
        {
            if (_allTalepler == null) return;

            string searchText = txtArama.Text?.ToLower() ?? string.Empty;
            string selectedStatus = (cmbFiltreOnayDurumu.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Tümü";

            var filtered = _allTalepler.AsEnumerable();

            // Onay durumu filtresi
            if (selectedStatus != "Tümü")
                filtered = filtered.Where(t => t.OnayDurumu == selectedStatus);

            // Metin arama
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(t =>
                    (t.DokumanAdi         != null && t.DokumanAdi.ToLower().Contains(searchText)) ||
                    (t.DegisikliginTanimi != null && t.DegisikliginTanimi.ToLower().Contains(searchText)) ||
                    (t.EtkilenenSurec     != null && t.EtkilenenSurec.ToLower().Contains(searchText)) ||
                    (t.EtkilenenKaynaklar != null && t.EtkilenenKaynaklar.ToLower().Contains(searchText)) ||
                    (t.RiskDegerlendirmesi!= null && t.RiskDegerlendirmesi.ToLower().Contains(searchText)) ||
                    (t.DegisiklikiTalepEden != null && t.DegisiklikiTalepEden.ToLower().Contains(searchText)) ||
                    (t.OnayDurumu         != null && t.OnayDurumu.ToLower().Contains(searchText))
                );
            }

            dgTalepler.ItemsSource = filtered.ToList();
        }

        private void TxtArama_TextChanged(object sender, TextChangedEventArgs e)
            => FilterData();

        private void CmbFiltreOnayDurumu_SelectionChanged(object sender, SelectionChangedEventArgs e)
            => FilterData();

        private void BtnFiltreTemizle_Click(object sender, RoutedEventArgs e)
        {
            txtArama.Text = string.Empty;
            cmbFiltreOnayDurumu.SelectedIndex = 0;
        }

        private void BtnYeni_Click(object sender, RoutedEventArgs e)
        {
            // Liste ekranından açılınca onay durumu seçilebilir (yetkili mod)
            var win = new DegisiklikTalebiDetay();
            if (win.ShowDialog() == true)
                LoadData();
        }

        private void BtnDuzenle_Click(object sender, RoutedEventArgs e)
        {
            if (dgTalepler.SelectedItem is DegisiklikTalebi selected)
                AcDetay(selected);
            else
                MessageBox.Show("Lütfen düzenlenecek kaydı seçin.", "Uyarı",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void DgTalepler_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgTalepler.SelectedItem is DegisiklikTalebi selected)
                AcDetay(selected);
        }

        private void AcDetay(DegisiklikTalebi talep)
        {
            var win = new DegisiklikTalebiDetay(talep);
            if (win.ShowDialog() == true)
                LoadData();
        }

        private void BtnSil_Click(object sender, RoutedEventArgs e)
        {
            if (!(dgTalepler.SelectedItem is DegisiklikTalebi selected))
            {
                MessageBox.Show("Lütfen silinecek kaydı seçin.", "Uyarı",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"'{selected.DokumanAdi}' dokümanına ait bu değişiklik talebini silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                _repo.Delete(selected.Id);
                MessageBox.Show("Kayıt başarıyla silindi.", "Bilgi",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme sırasında hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
