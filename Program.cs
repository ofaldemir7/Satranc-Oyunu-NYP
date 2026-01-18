using System;
using System.Windows.Forms;

namespace SatrancOyunu
{
    static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // DEĞİŞİKLİK BURADA YAPILDI:
            // Artık Form1 (Oyun) yerine MenuForm (Giriş Ekranı) ile başlıyoruz.
            Application.Run(new MenuForm());
        }
    }
}