using STDERP_EYS.DataAccess;
using STDERP_EYS.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using Excel = Microsoft.Office.Interop.Excel;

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

            if(!App.Flag_Guncelle)
            {
                btnGuncelle.Visibility = Visibility.Collapsed;
            }
            if (!App.Flag_Sil)
            {
                btnSil.Visibility = Visibility.Collapsed;
            }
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
        private void BtnExcelAktar_Click(object sender, RoutedEventArgs e)
        {
            var currentList = dgDokumanlar.ItemsSource as List<Dokuman>;
            if (currentList == null || currentList.Count == 0)
            {
                MessageBox.Show("Aktarılacak veri bulunamadı.", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var saveDialog = new Microsoft.Win32.SaveFileDialog
            {
                Title = "Excel Dosyası Kaydet",
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = "Dokuman_Listesi_" + DateTime.Now.ToString("yyyyMMdd_HHmmss")
            };

            if (saveDialog.ShowDialog() != true) return;

            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            Excel.Worksheet worksheet = null;

            try
            {
                excelApp = new Excel.Application();
                excelApp.Visible = false;
                excelApp.DisplayAlerts = false;

                workbook = excelApp.Workbooks.Add();
                worksheet = (Excel.Worksheet)workbook.Sheets[1];
                worksheet.Name = "Doküman Listesi";

                // Başlık Sütunları
                string[] headers = { "Kategori", "Doküman No", "Doküman Adı", "Rev No", "Rev Tarihi", "Rev Gerekçesi", "Hazırlayan", "Sorumlu", "Departman", "Aktif Mi?", "Dosya Yolu" };
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1] = headers[i];
                }

                // Başlık Formatlaması
                var headerRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, headers.Length]];
                headerRange.Font.Bold = true;
                headerRange.Font.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.White);
                headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(41, 128, 185));
                headerRange.Font.Size = 11;
                headerRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                headerRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                headerRange.Borders.Weight = Excel.XlBorderWeight.xlThin;

                // Veri Satırları
                for (int i = 0; i < currentList.Count; i++)
                {
                    var doc = currentList[i];
                    int row = i + 2;

                    worksheet.Cells[row, 1] = doc.KategoriAdi ?? "";
                    worksheet.Cells[row, 2] = doc.DokumanNo ?? "";
                    worksheet.Cells[row, 3] = doc.DokumanAdi ?? "";
                    worksheet.Cells[row, 4] = doc.RevizyonNo ?? "";
                    worksheet.Cells[row, 5] = doc.RevizyonTarihi?.ToString("dd.MM.yyyy") ?? "";
                    worksheet.Cells[row, 6] = doc.RevizyonGerekcesi ?? "";
                    worksheet.Cells[row, 7] = doc.Hazirlayan ?? "";
                    worksheet.Cells[row, 8] = doc.DokumanSorumlusu ?? "";
                    worksheet.Cells[row, 9] = doc.Departman ?? "";
                    worksheet.Cells[row, 10] = doc.Durumu ? "Evet" : "Hayır";
                    worksheet.Cells[row, 11] = doc.DosyaKlasorYolu ?? "";
                }

                // Veri alanı kenarlıkları
                if (currentList.Count > 0)
                {
                    var dataRange = worksheet.Range[worksheet.Cells[2, 1], worksheet.Cells[currentList.Count + 1, headers.Length]];
                    dataRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    dataRange.Borders.Weight = Excel.XlBorderWeight.xlThin;
                    dataRange.Borders.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.FromArgb(203, 213, 225));
                }

                // Sütun genişliklerini otomatik ayarla
                worksheet.Columns.AutoFit();

                // Kaydet
                workbook.SaveAs(saveDialog.FileName);

                MessageBox.Show($"{currentList.Count} kayıt başarıyla Excel'e aktarıldı.", "Bilgi", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Excel'e aktarım sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // COM nesnelerini serbest bırak (ÇOK ÖNEMLİ!)
                if (worksheet != null) Marshal.ReleaseComObject(worksheet);
                if (workbook != null)
                {
                    workbook.Close(false);
                    Marshal.ReleaseComObject(workbook);
                }
                if (excelApp != null)
                {
                    excelApp.Quit();
                    Marshal.ReleaseComObject(excelApp);
                }
            }
        }
    }
}
