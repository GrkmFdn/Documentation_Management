using System;
using System.Windows;

namespace STDERP_EYS.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataAccess.DatabaseHelper.CheckAndInsertMockData();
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
    }
}
