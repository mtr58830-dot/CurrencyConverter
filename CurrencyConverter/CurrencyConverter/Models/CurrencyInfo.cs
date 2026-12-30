using System;

namespace CurrencyConverter.Models
{
    /// <summary>
    /// معلومات عملة للعرض: الرمز الدولي + الاسم العربي.
    /// الرمز يُقرأ من ملفات JSON، والاسم العربي من CurrencyCatalog (لا يوجد في الملفات).
    /// </summary>
    public sealed class CurrencyInfo
    {
        public CurrencyInfo(string code, string arabicName)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("رمز العملة مطلوب", nameof(code));

            Code = code.Trim().ToUpperInvariant();
            ArabicName = string.IsNullOrWhiteSpace(arabicName) ? Code : arabicName.Trim();
        }

        /// <summary>الرمز الدولي (USD, ILS, ...).</summary>
        public string Code { get; }

        /// <summary>الاسم بالعربية (الدولار الأمريكي، الشيكل الإسرائيلي، ...).</summary>
        public string ArabicName { get; }

        public override string ToString()
        {
            return Code;
        }
    }
}
