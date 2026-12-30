using System;
using System.IO;

namespace CurrencyConverter.Utilities
{
    /// <summary>
    /// مسارات التطبيق — مجلد ملفات الأسعار يُشتق من مكان تنفيذ البرنامج
    /// (bin\Debug\Data) حتى يعمل التطبيق بعد نسخه لمكان آخر.
    /// </summary>
    public static class AppPaths
    {
        /// <summary>مجلد ملفات JSON المرفقة مع البرنامج.</summary>
        public static string DataFolder =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
    }
}
