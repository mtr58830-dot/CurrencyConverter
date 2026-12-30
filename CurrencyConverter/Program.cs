using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using CurrencyConverter.Services;
using CurrencyConverter.UI;

namespace CurrencyConverter
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // ثقافة ثابتة: فاصلة عشرية "." وتاريخ ميلادي بأرقام إنجليزية مهما كانت لغة الجهاز
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var auth = new AuthService();
            while (true)
            {
                using (var login = new LoginForm(auth))
                {
                    // إغلاق نافذة الدخول دون نجاح ينهي البرنامج
                    if (login.ShowDialog() != DialogResult.OK) return;
                }

                var services = new AppServices(); // جلسة جديدة: أرشيف ومفضلة فارغان
                var main = new MainForm(services);
                Application.Run(main);

                // تسجيل الخروج يعود لشاشة الدخول، وإغلاق النافذة ينهي البرنامج
                if (!main.LoggedOut) return;
            }
        }
    }
}
