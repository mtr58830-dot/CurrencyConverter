using System;
using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    /// <summary>
    /// يمثل أسعار صرف يوم واحد مقروءاً من ملف JSON واحد.
    /// جميع الأسعار وحدات من العملة مقابل دولار أمريكي واحد (base = USD).
    /// مثال: ILS = 3.2482 يعني 3.2482 شيكل لدولار واحد.
    /// </summary>
    public sealed class DailyRates
    {
        private readonly Dictionary<string, decimal> _rates;

        public DailyRates(DateTime date, string baseCurrency, IDictionary<string, decimal> rates)
        {
            if (rates == null)
                throw new ArgumentNullException(nameof(rates));
            if (string.IsNullOrWhiteSpace(baseCurrency))
                throw new ArgumentException("العملة المرجعية مطلوبة", nameof(baseCurrency));

            Date = date.Date;
            BaseCurrency = baseCurrency.Trim().ToUpperInvariant();

            // قاموس غير حساس لحالة الأحرف (ils = ILS) — أداء أفضل للبحث المتكرر
            _rates = new Dictionary<string, decimal>(rates, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>تاريخ الأسعار (بدون وقت).</summary>
        public DateTime Date { get; }

        /// <summary>العملة المرجعية — تكون USD دائماً حسب مواصفات المشروع.</summary>
        public string BaseCurrency { get; }

        /// <summary>عدد العملات المتوفرة في هذا اليوم.</summary>
        public int Count => _rates.Count;

        /// <summary>
        /// يبحث عن سعر العملة بشكل آمن: يعيد false بدل رمي استثناء
        /// إذا لم تكن العملة موجودة في هذا اليوم.
        /// </summary>
        public bool TryGetRate(string currencyCode, out decimal rate)
        {
            rate = 0m;
            if (string.IsNullOrWhiteSpace(currencyCode))
                return false;

            return _rates.TryGetValue(currencyCode.Trim(), out rate);
        }

        /// <summary>جميع العملات في هذا اليوم كقائمة (رمز، سعر) — للعرض في الجدول.</summary>
        public IReadOnlyList<KeyValuePair<string, decimal>> GetRateEntries()
        {
            return new List<KeyValuePair<string, decimal>>(_rates);
        }
    }
}
