using System;
using System.Windows.Forms;

namespace Postgresql_EF_KitapTakipSistemi
{
    internal static class Program
    {
        public static bool IsLoggedIn = false;  // Global login durumu

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            LoginForm login = new LoginForm();

            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Ödüncİslemleri());  // Ana formu aç
            }
            else
            {
                Application.Exit();  // Giriş başarısızsa program kapanır
            }
        }
    }


}