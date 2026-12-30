using System;
using System.Windows.Forms;
using CurrencyConverter.Services;
using CurrencyConverter.UI.Forms;
using CurrencyConverter.Utilities;

namespace CurrencyConverter
{
    /// <summary>نقطة دخول التطبيق.</summary>
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // FR-11: تحميل ملفات الأسعار المرفقة مرة واحدة عند بدء التشغيل
            // (لا إعادة قراءة لاحقاً — الأرشيف يبقى بالذاكرة طوال الجلسة)
            RateImportResult startup =
                SessionContext.Instance.Importer.LoadFolder(AppPaths.DataFolder);

            // FR-17: رسالة مفهومة إذا لم تتوفر أي أسعار أصلاً
            if (startup.SuccessCount == 0)
            {
                MessageBox.Show(
                    Messages.NoRatesAvailable,
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            Application.Run(new LoginForm());
        }
    }
}
