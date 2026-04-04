using System;
using System.Windows;

namespace STDERP_EYS.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnKategoriYonetimi_Click(object sender, RoutedEventArgs e)
        {
            var win = new KategoriYonetimi();
            win.ShowDialog();
        }

        private void BtnDokumanYonetimi_Click(object sender, RoutedEventArgs e)
        {
            var win = new DokumanYonetimi();
            win.ShowDialog();
        }

        private void BtnDegisiklikTalebiEkle_Click(object sender, RoutedEventArgs e)
        {
            var win = new DegisiklikTalebiEkle();
            win.ShowDialog();
        }

        private void BtnDegisiklikTalepleri_Click(object sender, RoutedEventArgs e)
        {
            var win = new DegisiklikTalepListesi();
            win.ShowDialog();
        }
    }
}
