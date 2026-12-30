using System;
using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    /// <summary>
    /// نتيجة التحليل التاريخي لعملة واحدة خلال فترة:
    /// النقاط المرتبة زمنياً + الإحصائيات المحسوبة منها.
    /// لا يُخترع أي يوم: النقاط هي الأيام المتوفرة فعلاً في الأرشيف فقط.
    /// </summary>
    public sealed class AnalysisResult
    {
        private readonly List<AnalysisPoint> _points;

        public AnalysisResult(IList<AnalysisPoint> points, string currencyCode,
                              DateTime fromDate, DateTime toDate)
        {
            CurrencyCode = currencyCode ?? string.Empty;
            FromDate = fromDate.Date;
            ToDate = toDate.Date;

            _points = points != null ? new List<AnalysisPoint>(points) : new List<AnalysisPoint>();

            // ترتيب زمني مضمون (ASC) بغض النظر عن ترتيب الوصول
            _points.Sort((a, b) => a.Date.CompareTo(b.Date));

            Count = _points.Count;
            if (Count > 0)
            {
                decimal min = _points[0].Rate;
                decimal max = _points[0].Rate;
                decimal sum = 0m;
                for (int i = 0; i < Count; i++)
                {
                    decimal rate = _points[i].Rate;
                    if (rate < min) min = rate;
                    if (rate > max) max = rate;
                    sum += rate;
                }
                Min = min;
                Max = max;
                Average = sum / Count;   // decimal بالكامل — بدون double
            }
        }

        /// <summary>العملة محل التحليل.</summary>
        public string CurrencyCode { get; }

        /// <summary>بداية الفترة المطلوبة.</summary>
        public DateTime FromDate { get; }

        /// <summary>نهاية الفترة المطلوبة.</summary>
        public DateTime ToDate { get; }

        /// <summary>النقاط المتاحة مرتبة زمنياً (للرسم).</summary>
        public IList<AnalysisPoint> Points => _points.AsReadOnly();

        /// <summary>عدد الأيام المتوفرة فعلاً (ليس أيام الفترة).</summary>
        public int Count { get; }

        /// <summary>هل توجد بيانات على الإطلاق؟ false = رسالة "لا توجد بيانات" بدون رسم.</summary>
        public bool HasData => Count > 0;

        /// <summary>أدنى سعر.</summary>
        public decimal Min { get; }

        /// <summary>أعلى سعر.</summary>
        public decimal Max { get; }

        /// <summary>المتوسط الحسابي.</summary>
        public decimal Average { get; }
    }
}
