using System;
using System.Globalization;
using CurrencyConverter.Models;
using CurrencyConverter.Utilities;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// محرك التحويل المالي — جميع الحسابات بـ decimal (بدون double)
    /// لتفادي أخطاء التمثيل العشري في العملات.
    /// </summary>
    public sealed class CurrencyConverterService : ICurrencyConverterService
    {
        public decimal Convert(decimal amount, string fromCode, string toCode, DailyRates rates)
        {
            if (rates == null)
                throw new ArgumentNullException(nameof(rates));

            if (amount < 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(amount), amount, Messages.AmountInvalid);

            decimal fromRate = GetRequiredRate(rates, fromCode);
            decimal toRate = GetRequiredRate(rates, toCode);

            // من_rate لا يمكن أن تكون صفر: القارئ يرفض ملفات الأسعار غير الموجبة،
            // وهذا فحص دفاعي إضافي (قسيمة على صفر) قبل القسمة.
            if (fromRate == 0m)
                throw new InvalidOperationException(
                    Messages.CurrencyNotAvailable(fromCode, rates.Date));

            return amount * (toRate / fromRate);
        }

        public decimal GetUnitRate(string fromCode, string toCode, DailyRates rates)
        {
            if (rates == null)
                throw new ArgumentNullException(nameof(rates));

            decimal fromRate = GetRequiredRate(rates, fromCode);
            decimal toRate = GetRequiredRate(rates, toCode);

            if (fromRate == 0m)
                throw new InvalidOperationException(
                    Messages.CurrencyNotAvailable(fromCode, rates.Date));

            return toRate / fromRate;
        }

        /// <summary>
        /// يجلب سعر عملة من اليوم المطلوب، أو يرمي استثناءً برسالة عربية
        /// إذا لم تكن العملة متوفرة في ذلك اليوم.
        /// </summary>
        private static decimal GetRequiredRate(DailyRates rates, string currencyCode)
        {
            decimal rate;
            if (string.IsNullOrWhiteSpace(currencyCode) ||
                !rates.TryGetRate(currencyCode, out rate))
            {
                string code = string.IsNullOrWhiteSpace(currencyCode) ? "؟" : currencyCode;
                throw new InvalidOperationException(
                    Messages.CurrencyNotAvailable(code, rates.Date));
            }

            return rate;
        }
    }
}
