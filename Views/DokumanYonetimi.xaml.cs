using Microsoft.Win32;
using STDERP_EYS.DataAccess;
using STDERP_EYS.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace STDERP_EYS.Views
{
    public partial class DokumanYonetimi : Window
    {
        private DokumanRepository _dokumanRepo;
        private KategoriRepository _kategoriRepo;
        private int _selectedId = 0;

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
                cmbKategori.ItemsSource = _kategoriRepo.GetAll();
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
                dgDokumanlar.ItemsSource = _dokumanRepo.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dokümanlar yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Dokuman FormGetir()
        {
            return new Dokuman
            {
                Id = _selectedId,
                KategoriId = cmbKategori.SelectedValue != null ? (int)cmbKategori.SelectedValue : 0,
                DokumanNo = txtDokumanNo.Text.Trim(),
                DokumanAdi = txtDokumanAdi.Text.Trim(),
                YayinTarihi = dpYayinTarihi.SelectedDate,
                RevizyonNo = txtRevizyonNo.Text.Trim(),
                RevizyonTarihi = dpRevizyonTarihi.SelectedDate,
                RevizyonGerekcesi = txtRevizyonGerekcesi.Text.Trim(),
                SaklamaSuresi = txtSaklamaSuresi.Text.Trim(),
                DokumanSorumlusu = txtSorumlu.Text.Trim(),
                Hazirlayan = txtHazirlayan.Text.Trim(),
                Onaylayan = txtOnaylayan.Text.Trim(),
                Departman = txtDepartman.Text.Trim(),
                Durumu = chkDurum.IsChecked ?? false,
                DosyaKlasorYolu = txtDosyaYolu.Text.Trim()
            };
        }

        private bool IsValid()
        {
            if (cmbKategori.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir kategori seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDokumanAdi.Text))
            {
                MessageBox.Show("Doküman adı zorunludur.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }

        private void BtnEkle_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid()) return;

            try
            {
                var doc = FormGetir();
                _dokumanRepo.Add(doc);
                MessageBox.Show("Doküman başarıyla eklendi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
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
                MessageBox.Show("Lütfen güncellenecek dokümanı seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!IsValid()) return;

            try
            {
                var doc = FormGetir();
                _dokumanRepo.Update(doc);
                MessageBox.Show("Doküman güncellendi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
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
                MessageBox.Show("Lütfen silinecek dokümanı seçin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Bu dokümanı silmek istediğinize emin misiniz?", "Onay", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _dokumanRepo.Delete(_selectedId);
                    MessageBox.Show("Doküman silindi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnDosyaSec_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Title = "Doküman Dosyası Seç";
            dialog.Filter = "Tüm Dosyalar (*.*)|*.*|Word Belgeleri (*.doc;*.docx)|*.doc;*.docx|PDF Dosyaları (*.pdf)|*.pdf|Excel Dosyaları (*.xls;*.xlsx)|*.xls;*.xlsx";
            
            if (dialog.ShowDialog() == true)
            {
                txtDosyaYolu.Text = dialog.FileName;
            }
        }

        private void BtnDosyaAc_Click(object sender, RoutedEventArgs e)
        {
            var path = txtDosyaYolu.Text.Trim();
            if (string.IsNullOrEmpty(path))
            {
                MessageBox.Show("Lütfen açılacak bir dosya seçin veya eklenmiş bir dokümanın yolunu kontrol edin.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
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

        private void BtnTemizle_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void DgDokumanlar_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDokumanlar.SelectedItem is Dokuman selected)
            {
                _selectedId = selected.Id;
                cmbKategori.SelectedValue = selected.KategoriId;
                txtDokumanNo.Text = selected.DokumanNo;
                txtDokumanAdi.Text = selected.DokumanAdi;
                dpYayinTarihi.SelectedDate = selected.YayinTarihi;
                txtRevizyonNo.Text = selected.RevizyonNo;
                dpRevizyonTarihi.SelectedDate = selected.RevizyonTarihi;
                txtRevizyonGerekcesi.Text = selected.RevizyonGerekcesi;
                txtSaklamaSuresi.Text = selected.SaklamaSuresi;
                txtSorumlu.Text = selected.DokumanSorumlusu;
                txtHazirlayan.Text = selected.Hazirlayan;
                txtOnaylayan.Text = selected.Onaylayan;
                txtDepartman.Text = selected.Departman;
                chkDurum.IsChecked = selected.Durumu;
                txtDosyaYolu.Text = selected.DosyaKlasorYolu;
            }
        }

        private void ClearForm()
        {
            _selectedId = 0;
            cmbKategori.SelectedValue = null;
            txtDokumanNo.Clear();
            txtDokumanAdi.Clear();
            dpYayinTarihi.SelectedDate = null;
            txtRevizyonNo.Clear();
            dpRevizyonTarihi.SelectedDate = null;
            txtRevizyonGerekcesi.Clear();
            txtSaklamaSuresi.Clear();
            txtSorumlu.Clear();
            txtHazirlayan.Clear();
            txtOnaylayan.Clear();
            txtDepartman.Clear();
            chkDurum.IsChecked = true;
            txtDosyaYolu.Clear();
            dgDokumanlar.SelectedItem = null;
        }
    }
}
