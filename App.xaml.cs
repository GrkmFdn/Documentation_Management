using STDERP_EYS.Views;
using System;
using System.Configuration;
using System.Data;
using System.Windows;

namespace STDERP_EYS
{
    public partial class App : Application
    {
        public static string ConnStr = null;
        public static string KullaniciAdi = null;
        public static bool Flag_Sil = false;
        public static bool Flag_Guncelle = false;
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            #region DEBUG
            string[] args = e.Args;

            args = new string[]
            {
                "Server=localhost\\MY_SERVER;Database=dbYetkilendirme;Trusted_Connection=True;",
                "admin",
                "true",
                "false"
            };

            if (args.Length < 4)
            {
                Environment.Exit(0);
                return;
            }

            App.ConnStr = args[0];
            App.KullaniciAdi = args[1];

            App.Flag_Sil = bool.TryParse(args[2], out var sil) && sil;
            App.Flag_Guncelle = bool.TryParse(args[3], out var guncelle) && guncelle;
            #endregion


            #region RELEASE
            //if (e.Args.Length < 4)
            //{
            //    Environment.Exit(0);
            //    return;
            //}

            //App.ConnStr = e.Args[0];

            //App.KullaniciAdi = e.Args[1];

            //// 3. parametre: Sil Flag (true/false)
            //if (!bool.TryParse(e.Args[2], out App.Flag_Sil))
            //{
            //    App.Flag_Sil = false; // default
            //}

            //// 4. parametre: G�ncelle Flag (true/false)
            //if (!bool.TryParse(e.Args[3], out App.Flag_Guncelle))
            //{
            //    App.Flag_Guncelle = false; // default
            //}
            #endregion
        }
    }
}
