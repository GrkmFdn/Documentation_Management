using STDERP_EYS.DataAccess;
using STDERP_EYS.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace STDERP_EYS.Views
{
    public partial class DokumanYonetimi : Window
    {
        private DokumanRepository _dokumanRepo;
        private KategoriRepository _kategoriRepo;
        private List<Dokuman> _allDokumanlar;

        public DokumanYonetimi()
        {
            InitializeComponent();
            _dokumanRepo = new DokumanRepository();
            _kategoriRepo = new KategoriRepository();
            LoadKategoriler();
            LoadData();
        }

        private void LoadKategoriler()
        {
            try
            {
                var kategoriler = _kategoriRepo.GetAll();
                kategoriler.Insert(0, new DokumanKategori { Id = 0, KategoriAdi = "Tüm Kategoriler" });
                cmbFiltreKategori.ItemsSource = kategoriler;
                cmbFiltreKategori.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategoriler yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                _allDokumanlar = _dokumanRepo.GetAll();
                FilterData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dokümanlar yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterData()
        {
            if (_allDokumanlar == null) return;
            
            string searchText = txtArama.Text?.ToLower() ?? "";
            int selectedKategoriId = cmbFiltreKategori.SelectedValue != null ? (int)cmbFiltreKategori.SelectedValue : 0;
            
            var filteredList = _allDokumanlar.AsEnumerable();

            if (selectedKategoriId > 0)
            {
                filteredList = filteredList.Where(d => d.KategoriId == selectedKategoriId);
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredList = filteredList.Where(d => 
                    (d.KategoriAdi != null && d.KategoriAdi.ToLower().Contains(searchText)) ||
                    (d.DokumanNo != null && d.DokumanNo.ToLower().Contains(searchText)) ||
                    (d.DokumanAdi != null && d.DokumanAdi.ToLower().Contains(searchText)) ||
                    (d.RevizyonNo != null && d.RevizyonNo.ToLower().Contains(searchText)) ||
                    (d.RevizyonGerekcesi != null && d.RevizyonGerekcesi.ToLower().Contains(searchText)) ||
                    (d.Hazirlayan != null && d.Hazirlayan.ToLower().Contains(searchText)) ||
                    (d.DokumanSorumlusu != null && d.DokumanSorumlusu.ToLower().Contains(searchText)) ||
                    (d.SaklamaSuresi != null && d.SaklamaSuresi.ToLower().Contains(searchText)) ||
                    (d.Departman != null && d.Departman.ToLower().Contains(searchText)) ||
                    (d.Onaylayan != null && d.Onaylayan.ToLower().Contains(searchText))
                );
            }

            dgDokumanlar.ItemsSource = filteredList.ToList();
        }

        private void TxtArama_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterData();
        }

        private void CmbFiltreKategori_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterData();
        }

        private void BtnFiltreTemizle_Click(object sender, RoutedEventArgs e)
        {
            cmbFiltreKategori.SelectedIndex = 0;
            txtArama.Text = string.Empty;
            btnFiltre.IsChecked = false;
        }

        private void BtnYeni_Click(object sender, RoutedEventArgs e)
        {
            var ekleGuncelleWindow = new DokumanEkleGuncelle();
            if (ekleGuncelleWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void BtnGuncelle_Click(object sender, RoutedEventArgs e)
        {
            if (dgDokumanlar.SelectedItem is Dokuman selectedDoc)
            {
                var ekleGuncelleWindow = new DokumanEkleGuncelle(selectedDoc);
                if (ekleGuncelleWindow.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Lütfen güncellenecek dokümanı seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DgDokumanlar_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgDokumanlar.SelectedItem is Dokuman selectedDoc)
            {
                var ekleGuncelleWindow = new DokumanEkleGuncelle(selectedDoc);
                if (ekleGuncelleWindow.ShowDialog() == true)
                {
                    LoadData();
                }
            }
        }

        private void BtnSil_Click(object sender, RoutedEventArgs e)
        {
            if (dgDokumanlar.SelectedItem is Dokuman selectedDoc)
            {
                var result = MessageBox.Show("Bu dokümanı silmek istediğinize emin misiniz?", "Onay", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _dokumanRepo.Delete(selectedDoc.Id);
                        MessageBox.Show("Doküman silindi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek dokümanı seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDataGridDosyaAc_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Dokuman selectedDoc)
            {
                var path = selectedDoc.DosyaKlasorYolu?.Trim();
                if (string.IsNullOrEmpty(path))
                {
                    MessageBox.Show("Bu dokümana ait bir dosya yolu bulunamadı.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!File.Exists(path))
                {
                    MessageBox.Show("Belirtilen yolda dosya bulunamadı.\n" + path, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                try
                {
                    Process.Start(path);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya açılırken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
