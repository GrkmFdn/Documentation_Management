using STDERP_EYS.DataAccess;
using STDERP_EYS.Models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace STDERP_EYS.Views
{
    public partial class KategoriYonetimi : Window
    {
        private KategoriRepository _repo;
        private int _selectedId = 0;

        public KategoriYonetimi()
        {
            InitializeComponent();
            _repo = new KategoriRepository();
            LoadData();

            if (!App.Flag_Guncelle)
            {
                btnGuncelle.Visibility = Visibility.Collapsed;
            }
            if (!App.Flag_Sil)
            {
                btnSil.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadData()
        {
            try
            {
                dgKategoriler.ItemsSource = _repo.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEkle_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                MessageBox.Show("Kategori adı boş olamaz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _repo.Add(new DokumanKategori { KategoriAdi = txtKategoriAdi.Text.Trim() });
                MessageBox.Show("Kategori eklendi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGuncelle_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Lütfen güncellenecek kategoriyi seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                MessageBox.Show("Kategori adı boş olamaz.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _repo.Update(new DokumanKategori { Id = _selectedId, KategoriAdi = txtKategoriAdi.Text.Trim() });
                MessageBox.Show("Kategori güncellendi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSil_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Lütfen silinecek kategoriyi seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Bu kategoriyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _repo.Delete(_selectedId);
                    MessageBox.Show("Kategori silindi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme sırasında hata oluştu. Bu kategoriye bağlı dokümanlar olabilir.\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnTemizle_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void DgKategoriler_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgKategoriler.SelectedItem is DokumanKategori selected)
            {
                _selectedId = selected.Id;
                txtKategoriAdi.Text = selected.KategoriAdi;
            }
        }

        private void ClearForm()
        {
            _selectedId = 0;
            txtKategoriAdi.Clear();
            dgKategoriler.SelectedItem = null;
        }
    }
}
