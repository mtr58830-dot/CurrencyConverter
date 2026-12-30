using System;
using System.Collections.Generic;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// خريطة الرموز ← الأسماء العربية للعملات.
    /// ملفات JSON تحتوي الرموز فقط، لذا أُضيفت الأسماء العربية هنا (قرار D4).
    /// غير حساسة لحالة الأحرف، وتعيد الرمز نفسه عند عدم الوجود (لا استثناء في العرض).
    /// </summary>
    public static class CurrencyCatalog
    {
        private static readonly Dictionary<string, string> ArabicNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "USD", "الدولار الأمريكي" },
                { "ILS", "الشيكل الإسرائيلي" },
                { "JOD", "الدينار الأردني" },
                { "EGP", "الجنيه المصري" },
                { "SAR", "الريال السعودي" },
                { "AED", "الدرهم الإماراتي" },
                { "KWD", "الدينار الكويتي" },
                { "QAR", "الريال القطري" },
                { "BHD", "الدينار البحريني" },
                { "OMR", "الريال العُماني" },
                { "TRY", "الليرة التركية" }
            };

        /// <summary>الاسم العربي للعملة، أو الرمز نفسه إن لم يكن معروفاً.</summary>
        public static string GetName(string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                return string.Empty;

            string name;
            return ArabicNames.TryGetValue(currencyCode.Trim(), out name)
                ? name
                : currencyCode.Trim().ToUpperInvariant();
        }

        /// <summary>هل الرمز موجود في الخريطة؟</summary>
        public static bool Contains(string currencyCode)
        {
            return !string.IsNullOrWhiteSpace(currencyCode) &&
                   ArabicNames.ContainsKey(currencyCode.Trim());
        }

        /// <summary>معلومات عملة للعرض (رمز + اسم).</summary>
        public static CurrencyInfo GetInfo(string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
                throw new ArgumentException("رمز العملة مطلوب", nameof(currencyCode));

            return new CurrencyInfo(currencyCode, GetName(currencyCode));
        }
    }
}
