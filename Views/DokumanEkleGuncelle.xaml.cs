using Microsoft.Win32;
using STDERP_EYS.DataAccess;
using STDERP_EYS.Models;
using System;
using System.Windows;

namespace STDERP_EYS.Views
{
    public partial class DokumanEkleGuncelle : Window
    {
        private KategoriRepository _kategoriRepo;
        private DokumanRepository _dokumanRepo;
        private Dokuman _dokumanToUpdate;
        private bool _isUpdate;

        public DokumanEkleGuncelle(Dokuman dokuman = null)
        {
            InitializeComponent();
            _kategoriRepo = new KategoriRepository();
            _dokumanRepo = new DokumanRepository();
            
            LoadKategoriler();

            if (dokuman != null)
            {
                _dokumanToUpdate = dokuman;
                _isUpdate = true;
                txtBaslik.Text = "Doküman Güncelle";
                btnKaydet.Content = "Güncelle";
                SetFormFields(dokuman);
            }
            else
            {
                _isUpdate = false;
                txtBaslik.Text = "Yeni Doküman Ekle";
                btnKaydet.Content = "Ekle";
            }

            if (!App.Flag_Guncelle)
            {
                btnKaydet.Visibility = Visibility.Collapsed;
            }
            if (!App.Flag_Sil)
            {
                btnDosyaKaldir.Visibility = Visibility.Collapsed;
            }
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

        private void SetFormFields(Dokuman selected)
        {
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

        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid()) return;

            var doc = new Dokuman
            {
                Id = _isUpdate ? _dokumanToUpdate.Id : 0,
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

            try
            {
                if (_isUpdate)
                {
                    _dokumanRepo.Update(doc);
                    MessageBox.Show("Doküman güncellendi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _dokumanRepo.Add(doc);
                    MessageBox.Show("Doküman başarıyla eklendi.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDosyaKaldir_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDosyaYolu.Text))
            {
                MessageBox.Show("Kaldırılacak bir dosya ilişkisi bulunamadı.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show("Dosya ilişkisini kaldırmak istediğinize emin misiniz?", "Onay", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                txtDosyaYolu.Text = string.Empty;
            }
        }

        private void BtnIptal_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
