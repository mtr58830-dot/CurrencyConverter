using System;
using System.Collections.Generic;
using CurrencyConverter.DataAccess;
using CurrencyConverter.Models;
using CurrencyConverter.Utilities;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// تنفيذ التحليل التاريخي:
    /// 1) جلب أيام الفترة من الأرشيف (مرتبة أصلاً — SortedList)
    /// 2) سحب سعر العملة المختارة من كل يوم متاح فقط
    /// 3) إرجاع AnalysisResult يحسب النقاط والإحصائيات
    /// اليوم الناقص أو يوم بلا عملة = لا نقطة (لا اختلاق بيانات FR-35).
    /// </summary>
    public sealed class AnalysisService : IAnalysisService
    {
        public AnalysisResult Analyze(RateArchive archive, DateTime from, DateTime to, string currencyCode)
        {
            if (archive == null)
                throw new ArgumentNullException(nameof(archive));

            if (string.IsNullOrWhiteSpace(currencyCode))
                throw new ArgumentException("رمز العملة مطلوب", nameof(currencyCode));

            if (from.Date > to.Date)
                throw new ArgumentException(Messages.DateRangeInvalid, nameof(from));

            string code = currencyCode.Trim().ToUpperInvariant();
            var points = new List<AnalysisPoint>();

            foreach (DailyRates day in archive.GetRange(from, to))
            {
                decimal rate;
                if (day.TryGetRate(code, out rate))
                {
                    points.Add(new AnalysisPoint(day.Date, rate));
                }
                // هذه العملة غير متوفرة في هذا اليوم → لا نضيف نقطة ولا قيمة مخترعة
            }

            return new AnalysisResult(points, code, from, to);
        }
    }
}
