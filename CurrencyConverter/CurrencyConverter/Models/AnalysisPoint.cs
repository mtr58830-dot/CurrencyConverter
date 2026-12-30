using System;

namespace CurrencyConverter.Models
{
    /// <summary>
    /// نقطة واحدة على الرسم البياني التاريخي: تاريخ + سعر صرف العملة مقابل الدولار.
    /// </summary>
    public sealed class AnalysisPoint
    {
        public AnalysisPoint(DateTime date, decimal rate)
        {
            Date = date.Date;
            Rate = rate;
        }

        /// <summary>تاريخ النقطة.</summary>
        public DateTime Date { get; }

        /// <summary>عدد وحدات العملة مقابل دولار واحد في هذا التاريخ.</summary>
        public decimal Rate { get; }

        public override string ToString()
        {
            return $"{Date:yyyy-MM-dd} = {Rate}";
        }
    }
}
